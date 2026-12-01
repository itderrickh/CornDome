function callFilter() {
    var cards = document.querySelectorAll('#card-list .card-container');
    filterDataset(cards);
};

document.getElementById("cardTypeFilter").onchange = function () {
    filterFunctions.cardType = this.value;
    callFilter()
};

var landscapeCheckboxes = document.querySelectorAll(".landscape-checkbox");
landscapeCheckboxes.forEach(x => {
    x.onchange = function () {
        if (this.checked) {
            filterFunctions.landscape.append(this.value);
        } else {
            var indexToRemove = filterFunctions.landscape.indexOf(this.value);
            filterFunctions.landscape.splice(indexToRemove, 1);
        }

        callFilter()
    }
});

document.getElementById("costFilter").oninput = function () {
    filterFunctions.cost = this.value !== "" ? parseInt(this.value) : null;
    callFilter()
};

document.getElementById("attackFilter").oninput = function () {
    filterFunctions.attack = this.value !== "" ? parseInt(this.value) : null;
    callFilter()
};

document.getElementById("defenseFilter").oninput = function () {
    filterFunctions.defense = this.value !== "" ? parseInt(this.value) : null;
    callFilter()
};

document.getElementById("abilityFilter").oninput = function () {
    filterFunctions.ability = this.value;
    callFilter()
};

document.getElementById("nameFilter").oninput = function () {
    filterFunctions.name = this.value;
    callFilter()
};

function getDeckText() {
    var landscapes = {};
    for (var landscape of deck.landscapes) {
        if (!landscapes.hasOwnProperty(landscape.name))
            landscapes[landscape.name] = 1;
        else
            landscapes[landscape.name]++;
    }

    var creatures = {};
    for (var creature of deck.cards.filter((x) => x.cardType === CardType.Creature)) {
        if (!creatures.hasOwnProperty(creature.name))
            creatures[creature.name] = 1;
        else
            creatures[creature.name]++;
    }

    var spells = {};
    for (var spell of deck.cards.filter((x) => x.cardType === CardType.Spell)) {
        if (!spells.hasOwnProperty(spell.name))
            spells[spell.name] = 1;
        else
            spells[spell.name]++;
    }

    var buildings = {};
    for (var building of deck.cards.filter((x) => x.cardType === CardType.Building)) {
        if (!buildings.hasOwnProperty(building.name))
            buildings[building.name] = 1;
        else
            buildings[building.name]++;
    }

    var teamworks = {};
    for (var teamwork of deck.cards.filter((x) => x.cardType === CardType.Teamwork)) {
        if (!teamworks.hasOwnProperty(teamwork.name))
            teamworks[teamwork.name] = 1;
        else
            teamworks[teamwork.name]++;
    }

    var template = "Hero\n";
    if (deck.hero !== null) {
        template += deck.hero.name + '\n\n';
    } else {
        template += "\n";
    }
    template += `Landscapes\n`

    Object.keys(landscapes).forEach(x => template += `${landscapes[x]} - ${x}\n`);

    if (Object.keys(creatures).length > 0) {
        template += "\nCreatures\n";
        Object.keys(creatures).forEach(x => template += `${creatures[x]} - ${x}\n`);
    }

    if (Object.keys(spells).length > 0) {
        template += "\nSpells\n";
        Object.keys(spells).forEach(x => template += `${spells[x]} - ${x}\n`);
    }

    if (Object.keys(buildings).length > 0) {
        template += "\nBuildings\n";
        Object.keys(buildings).forEach(x => template += `${buildings[x]} - ${x}\n`);
    }

    if (Object.keys(teamworks).length > 0) {
        template += "\nTeamworks\n";
        Object.keys(teamworks).forEach(x => template += `${teamworks[x]} - ${x}\n`);
    }
    

    return template;
}

function getDeckTextUntapGG() {
    var landscapes = {};
    for (var landscape of deck.landscapes) {
        if (!landscapes.hasOwnProperty(landscape.name))
            landscapes[landscape.name] = 1;
        else
            landscapes[landscape.name]++;
    }

    var creatures = {};
    for (var creature of deck.cards.filter((x) => x.cardType === CardType.Creature)) {
        if (!creatures.hasOwnProperty(creature.name))
            creatures[creature.name] = 1;
        else
            creatures[creature.name]++;
    }

    var spells = {};
    for (var spell of deck.cards.filter((x) => x.cardType === CardType.Spell)) {
        if (!spells.hasOwnProperty(spell.name))
            spells[spell.name] = 1;
        else
            spells[spell.name]++;
    }

    var buildings = {};
    for (var building of deck.cards.filter((x) => x.cardType === CardType.Building)) {
        if (!buildings.hasOwnProperty(building.name))
            buildings[building.name] = 1;
        else
            buildings[building.name]++;
    }

    var teamworks = {};
    for (var teamwork of deck.cards.filter((x) => x.cardType === CardType.Teamwork)) {
        if (!teamworks.hasOwnProperty(teamwork.name))
            teamworks[teamwork.name] = 1;
        else
            teamworks[teamwork.name]++;
    }

    var template = "";
    if (deck.hero !== null) {
        template += '1 ' + deck.hero.name + '\n';
    } else {
        template += "\n";
    }

    Object.keys(landscapes).forEach(x => template += `${landscapes[x]} ${x}\n`);

    if (Object.keys(creatures).length > 0) {
        Object.keys(creatures).forEach(x => template += `${creatures[x]} ${x}\n`);
    }

    if (Object.keys(spells).length > 0) {
        Object.keys(spells).forEach(x => template += `${spells[x]} ${x}\n`);
    }

    if (Object.keys(buildings).length > 0) {
        Object.keys(buildings).forEach(x => template += `${buildings[x]} ${x}\n`);
    }

    if (Object.keys(teamworks).length > 0) {
        Object.keys(teamworks).forEach(x => template += `${teamworks[x]} ${x}\n`);
    }


    return template;
}

document.getElementById("textExport").onclick = function () {
    var deckList = getDeckText();
    var field = document.getElementById("textExportField");

    field.value = deckList;
};

document.getElementById("textExportUntap").onclick = function () {
    var deckList = getDeckTextUntapGG();
    var field = document.getElementById("textExportField");

    field.value = deckList;
}

document.getElementById("permalinkExport").onclick = function () {
    var query = new URLSearchParams(document.location.search);
    var deck = query.get("deck");
    var gzdeck = query.get("gzdeck");

    var deckQuery = "";
    if (deck) {
        deckQuery = "?deck=" + deck;
    } else if (gzdeck) {
        deckQuery = "?gzdeck=" + gzdeck;
    }

    var newURL = window.location.protocol + "//" + window.location.host + "/Deck" + deckQuery
    navigator.clipboard.writeText(newURL);
    alert('Copied to clipboard!');
};

var addButtons = document.querySelectorAll('.add');
addButtons.forEach(x => x.onclick = function () {
    var dataset = x.parentElement.parentElement.dataset;
    var cardElement = {
        cardImage: dataset.cardImage,
        cardType: dataset.cardType,
        landscape: dataset.landscape,
        name: dataset.name,
        ability: dataset.ability,
        cost: dataset.cost,
        attack: dataset.attack,
        defense: dataset.defense,
        id: dataset.id
    };

    if (cardElement.cardType === CardType.Hero) {
        deck.hero = cardElement;
        renderHero();
    }
    else if (cardElement.cardType === CardType.Landscape && deck.landscapes.length < 4) {
        deck.landscapes.push(cardElement);
        renderLandscapes();
    }
    else if (cardElement.cardType !== CardType.Landscape && cardElement.cardType !== CardType.Hero) {
        deck.cards.push(cardElement);
        renderCards();
    }
    renderData();
});

function setupRemoveClicks() {
    var removeButtons = document.querySelectorAll('.remove');
    removeButtons.forEach(x => x.onclick = function () {
        var dataset = x.parentElement.dataset;

        if (dataset.cardType === CardType.Hero) {
            deck.hero = null;
            renderHero();
        }
        else if (dataset.cardType === CardType.Landscape) {
            var index = deck.landscapes.map(function (e) { return e.id; }).indexOf(dataset.id);
            deck.landscapes.splice(index, 1);
            renderLandscapes();
        }
        else {
            var index = deck.cards.map(function (e) { return e.id; }).indexOf(dataset.id);
            deck.cards.splice(index, 1);
            renderCards();
        }
        renderData();
    });
}

document.getElementById("importDeckButton").onclick = async function () {
    const errorBox = document.getElementById('importApiError');

    const token = document.querySelector(
        'input[name="__RequestVerificationToken"]'
    ).value;

    const params = new URLSearchParams(window.location.search);
    const deckId = params.get('id');

    const visibility = parseInt(document.getElementById("importDeckVisibility").value, 10);
    const description = document.getElementById("importDeckDescription").value;
    const deckName = document.getElementById("importDeckName").value;
    const deckContent = document.getElementById('importDeckText').value;

    const response = await fetch('/api/Decks/import', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'RequestVerificationToken': token
        },
        body: JSON.stringify({
            deckContent: deckContent,
            deckName: deckName,
            visibility: visibility,
            description: description,
            iconId: -1
        })
    });

    const result = await response.json();

    if (!response.ok) {
        const title = document.getElementById('importApiErrorTitle');
        const list = document.getElementById('importApiErrorList');

        title.textContent = result.title || 'Something went wrong';

        list.innerHTML = '';

        if (result.errors) {
            for (const [field, messages] of Object.entries(result.errors)) {
                for (const msg of messages) {
                    const li = document.createElement('li');

                    const strong = document.createElement('strong');
                    strong.textContent = field + ': ';

                    li.appendChild(strong);
                    li.appendChild(document.createTextNode(msg));

                    list.appendChild(li);
                }
            }
        }

        errorBox.classList.remove('d-none');
    }
    else {
        alert(result.message);
        const modalElement = document.getElementById('importModal');
        const modal = bootstrap.Modal.getInstance(modalElement);

        modal.hide();
        errorBox.classList.add('d-none');
        window.location.href = `/Deck?id=${result.deckId}`;
    }
}

document.getElementById("saveDatabaseButton").onclick = async function () {
    const errorBox = document.getElementById('apiError');

    const token = document.querySelector(
        'input[name="__RequestVerificationToken"]'
    ).value;

    const params = new URLSearchParams(window.location.search);
    const deckId = params.get('id');

    const visibility = parseInt(document.getElementById("deckVisibility").value, 10);
    const description = document.getElementById("deckDescription").value;
    const deckName = document.getElementById("deckName").value;
    const iconId = document.getElementById("deckIconCardId").value;

    const response = await fetch('/api/Decks', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'RequestVerificationToken': token
        },
        body: JSON.stringify({
            deckContent: deckToString(),
            visibility: visibility,
            description: description,
            iconId: iconId == "" ? -1 : iconId,
            deckName: deckName,
            deckId: deckId
        })
    });

    const result = await response.json();

    if (!response.ok) {
        const title = document.getElementById('apiErrorTitle');
        const list = document.getElementById('apiErrorList');

        title.textContent = result.title || 'Something went wrong';

        list.innerHTML = '';

        if (result.errors) {
            for (const [field, messages] of Object.entries(result.errors)) {
                for (const msg of messages) {
                    const li = document.createElement('li');

                    const strong = document.createElement('strong');
                    strong.textContent = field + ': ';

                    li.appendChild(strong);
                    li.appendChild(document.createTextNode(msg));

                    list.appendChild(li);
                }
            }
        }

        errorBox.classList.remove('d-none');
    }
    else {
        alert(result.message);
        const modalElement = document.getElementById('saveModal');
        const modal = bootstrap.Modal.getInstance(modalElement);

        modal.hide();
        errorBox.classList.add('d-none');
    }
}

document.getElementById('saveModal').addEventListener('hidden.bs.modal', function () {
    const errorBox = document.getElementById('apiError');
    errorBox.classList.add('d-none');
});