using CornDome.Common.Repository;
using CornDome.Common;
using CornDome.Models;
using CornDome.Models.Main;
using CornDome.Models.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using CornDome.Api.Attributes;
using CornDome.Api.Controllers;

namespace CornDome.Controllers
{
    public class SaveDeckRequest
    {
        [Required(ErrorMessage = "Deck cannot be empty")]
        public required string DeckContent { get; set; }
        [Required]
        public DeckVisibility Visibility { get; set; }
        [StringLength(400)]
        public string Description { get; set; } = "";
        [Required]
        public int IconId { get; set; }
        public int? DeckId { get; set; }
        [Required]
        [StringLength(100)]
        public required string DeckName { get; set; }
    }

    public class ToggleLikeRequest
    {
        public int DeckId { get; set; }
    }

    public class AddDeckCommentRequest
    {
        [Required]
        [StringLength(400, MinimumLength = 1)]
        public required string CommentText { get; set; }
    }

    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DecksController(UserManager<User> userManager, IDeckRepository deckRepository, ILogEntryRepository logEntryRepository, ICardRepository cardRepository) : AuthorizedBaseController(userManager)
    {
        [HttpGet]
        [AllowAnonymous]
        [RequireUserAgent]
        public async Task<IActionResult> GetDecks([FromQuery] int limit = ApiPagination.DefaultLimit, [FromQuery] int offset = ApiPagination.DefaultOffset)
        {
            if (limit < 1 || limit > 100)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid limit",
                    Detail = $"Limit must be between 1 and {100}.",
                    Status = StatusCodes.Status400BadRequest
                });
            }

            if (offset < 0)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid offset",
                    Detail = "Offset must be zero or greater.",
                    Status = StatusCodes.Status400BadRequest
                });
            }

            var stopwatch = Stopwatch.StartNew();
            (int count, List<Deck> decks) = deckRepository.GetAllVisibleDecks(string.Empty, null, offset, limit, "newest");
            var serializedDecks = decks.Select(x => new SerializableDeck(x));
            stopwatch.Stop();

            var response = new ApiCollectionResponse<object>
            {
                Data = serializedDecks.Cast<object>().ToList(),
                Elapsed = stopwatch.Elapsed.TotalMilliseconds,
                Next = ApiPagination.GetNextUrl(Request, count, limit, offset),
                Total = count,
                Count = serializedDecks.Count(),
                Limit = limit,
                Offset = offset
            };

            return Ok(response);
        }

        [HttpDelete("{deckId}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveDeck(int deckId)
        {
            var loggedInUser = await GetUser();
            if (loggedInUser == null)
            {
                return Unauthorized();
            }

            var deck = deckRepository.GetDeck(deckId);
            if (deck != null && deck.UserId == loggedInUser.Id)
            {
                var success = deckRepository.DeleteDeck(deckId);
                if (success)
                {
                    return NoContent();
                }
                else
                {
                    return BadRequest();
                }
            }
            else
            {
                return Unauthorized();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddOrUpdateDeck([FromBody] SaveDeckRequest request)
        {
            var loggedInUser = await GetUser();
            if (loggedInUser == null)
            {
                return Unauthorized();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid deck data.",
                    errors = ModelState
                        .Where(x => x.Value?.Errors.Count > 0)
                        .ToDictionary(
                            x => x.Key,
                            x => x.Value!.Errors.Select(e => e.ErrorMessage)
                        )
                });
            }

            var whereDidIFail = "";
            var isSuccess = false;
            // This deck exists already
            if (request.DeckId.HasValue)
            {
                var deck = deckRepository.GetDeck(request.DeckId.Value);
                // My deck
                if (deck != null && deck.UserId == loggedInUser.Id)
                {
                    isSuccess = deckRepository.ChangeDeckSettings(deck.Id, request.Visibility, request.Description, request.IconId, request.DeckName);
                    if (!isSuccess)
                        whereDidIFail += "Changing deck settings;";

                    isSuccess = deckRepository.ChangeDeckValue(deck.Id, request.DeckContent);

                    if (!isSuccess)
                        whereDidIFail += "Changing deck value;";
                }
                // Someone elses deck
                else if (deck != null && deck.UserId != loggedInUser.Id)
                {
                    isSuccess = deckRepository.AddDeck(new Deck()
                    {
                        Created = DateTime.Now,
                        DeckString = request.DeckContent,
                        DeckName = request.DeckName,
                        Description = request.Description,
                        IconCardId = request.IconId,
                        Modified = DateTime.Now,
                        UserId = loggedInUser.Id,
                        Visibility = request.Visibility
                    });

                    if (!isSuccess)
                        whereDidIFail += "Saving a deck from someone else;";
                }
            }
            else
            {
                isSuccess = deckRepository.AddDeck(new Deck()
                {
                    Created = DateTime.Now,
                    DeckString = request.DeckContent,
                    DeckName = request.DeckName,
                    Description = request.Description,
                    IconCardId = request.IconId,
                    Modified = DateTime.Now,
                    UserId = loggedInUser.Id,
                    Visibility = request.Visibility
                });

                if (!isSuccess)
                    whereDidIFail += "Saving my deck;";
            }

            if (isSuccess)
            {
                return Ok(new
                {
                    success = true,
                    message = "Deck saved successfully."
                });
            }
            else
            {
                await logEntryRepository.InsertAsync(new LogEntry()
                {
                    QueryString = "",
                    Method = "POST",
                    Path = "api/Decks",
                    RemoteIp = HttpContext.Connection.RemoteIpAddress?.ToString(),
                    Exception = $"{whereDidIFail} Body: {JsonConvert.SerializeObject(request)}",
                    StatusCode = 400,
                    UserName = loggedInUser.UserName,
                    Timestamp = DateTime.Now,
                    UserAgent = HttpContext?.Request?.Headers?.UserAgent
                });
                return BadRequest(new
                {
                    success = false,
                    message = "Deck did not save successfully."
                });
            }
        }


        [HttpPost("import")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ImportDeck([FromBody] SaveDeckRequest request)
        {
            var loggedInUser = await GetUser();

            if (loggedInUser == null)
                return Unauthorized();

            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid import data."
                });

            if (string.IsNullOrWhiteSpace(request.DeckContent))
                return BadRequest(new
                {
                    success = false,
                    message = "Deck cannot be empty."
                });

            // Retrieve cards for name matching.
            var cards = cardRepository.GetAll();

            var importResult = DeckImporter.Import(request.DeckContent, cards);

            if (importResult.Errors.Any())
                return BadRequest(new
                {
                    success = false,
                    message = "Some cards could not be imported.",
                    errors = new Dictionary<string, IEnumerable<string>>
                    {
                        ["Card could not be found"] = importResult.Errors
                    }
                });

            if (string.IsNullOrWhiteSpace(importResult.DeckString))
                return BadRequest(new
                {
                    success = false,
                    message = "Unable to generate deck."
                });

            int heroId = -1;
            var heroIdString = importResult.DeckString.Split(';')[0];

            if (!string.IsNullOrWhiteSpace(heroIdString) && !int.TryParse(heroIdString, out heroId))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid hero."
                });
            }

            var deckToSave = new Deck()
            {
                Created = DateTime.Now,
                DeckString = importResult.DeckString,
                DeckName = request.DeckName,
                Description = request.Description,
                IconCardId = heroId,
                Modified = DateTime.Now,
                UserId = loggedInUser.Id,
                Visibility = request.Visibility
            };
            var success = deckRepository.AddDeck(deckToSave);

            if (success)
                return Ok(new
                {
                    success = true,
                    message = "Deck imported successfully.",
                    deckId = deckToSave.Id
                });

            return BadRequest(new
            {
                success = false,
                message = "Deck did not import successfully."
            });
        }


        [HttpPost("{deckId}/like")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleDeckLike(int deckId)
        {
            var loggedInUser = await GetUser();
            if (loggedInUser == null)
            {
                return Unauthorized();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid deck data.",
                    errors = ModelState
                        .Where(x => x.Value?.Errors.Count > 0)
                        .ToDictionary(
                            x => x.Key,
                            x => x.Value!.Errors.Select(e => e.ErrorMessage)
                        )
                });
            }

            var deck = deckRepository.GetDeck(deckId);
            if (deck != null)
            {
                var liked = deckRepository.ToggleLike(loggedInUser.Id, deckId);
                return Ok(new
                {
                    success = true,
                    liked
                });
            }
            else
            {
                return BadRequest(new
                {
                    success = false
                });
            }
        }

        [HttpPost("{deckId}/comments")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(int deckId, [FromBody] AddDeckCommentRequest request)
        {
            var loggedInUser = await GetUser();

            if (loggedInUser == null)
                return Unauthorized();

            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Comment must be between 1 and 400 characters."
                });
            }

            var deck = deckRepository.GetDeck(deckId);

            if (deck == null ||
                !deckRepository.DoesUserHaveAccess(deckId, loggedInUser.Id))
            {
                return NotFound(new
                {
                    success = false,
                    message = "Deck not found."
                });
            }

            var commentText = request.CommentText.Trim();

            if (string.IsNullOrWhiteSpace(commentText))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Comment cannot be empty."
                });
            }

            var success = deckRepository.AddComment(
                loggedInUser.Id,
                deckId,
                commentText
            );

            if (!success)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Unable to add comment."
                });
            }

            return Ok(new
            {
                success = true,
                comment = new
                {
                    commentText,
                    user = new
                    {
                        userName = loggedInUser.UserName,
                        id = loggedInUser.Id,
                        userRoles = loggedInUser.UserRoles
                    },
                    timestamp = DateTime.Now.ToString("o")
                }
            });
        }
    }
}
