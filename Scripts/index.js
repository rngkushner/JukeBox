let allSongs = new Map();
let tunerData = null;
let currentSong = null;
const urlMod = ((document.URL.indexOf("localhost") > -1) || (document.URL.indexOf("192.168") > -1)) && (document.URL.indexOf("44352") === -1) ? '/jukebox/' : '/';

// PlayListManager handles playlist (right side) functionality
class PlayListManager {
    buildPlaylist() {
        let playlistDiv = document.getElementById('playlistListing');

        if (document.getElementById('playlistListing').querySelectorAll("DIV").length === Array.from(allSongs.keys()).length) {
            return;
        }
 
        let str = '';
        for (const s of allSongs.keys()) {
            let song = allSongs.get(s);
            str += "<div class='PlayListEditorRow' style='display:block'><input class='form-check-input' type='checkbox' id='" + s + "' /> " +
                "<button class='btn btn-success btn-sm' data-id='" + s + "' >&nbsp;>&nbsp;</button> " +
                song.title + " - " + song.artist + " - " + song.album + "</div>";
        };

        playlistDiv.innerHTML = str;
    }

    filterPlaylist() {
        let filterVal = document.getElementById('playlistSongFilter').value;
        let byTitle = document.getElementById('filterName').checked;
        let byArtist = document.getElementById('filterArtist').checked;
        let byAlbum = document.getElementById('filterAlbum').checked;

        let searchByContains = document.getElementById('searchTypeContains').checked;

        let filteredCount = 0;

        allSongs.forEach((song, key) => {

            let searchArr = [];
            if (byTitle && song.title) {
                searchArr.push(song.title.toLowerCase());
            }
            if (byArtist && song.artist) {
                searchArr.push(song.artist.toLowerCase());
            }
            if (byAlbum && song.album) {
                searchArr.push(song.album.toLowerCase());
            }

            if (searchByContains) {
                let songString = searchArr.join();
                if ((songString).includes(filterVal.toLowerCase())) {
                    document.getElementById(key).parentElement.style.display = 'block';
                    filteredCount++;
                } else {
                    document.getElementById(key).parentElement.style.display = 'none';
                }
            } else {
                let found = false;
                for (let i = 0; i < searchArr.length; i++) {
                    if (searchArr[i].toLowerCase().startsWith(filterVal.toLowerCase())) {
                        document.getElementById(key).parentElement.style.display = 'block';
                        filteredCount++;
                        found = true;
                        break;
                    }
                }

                if (!found) {
                    document.getElementById(key).parentElement.style.display = 'none';
                }
            }
        });

        document.getElementById("filteredSongsCount").innerText = filteredCount + " songs";
    }

    savePlaylist() {

        if (document.getElementById('playlistName').value === '') {
            alert('Please name your playlist.');
            return;
        }

        let me = this;
        let playListSongs = Array.from(playlistListing.querySelectorAll('input:checked')).map(s => s.id);

        if (playListSongs.length == 0) {
            alert('Please select at least one song. Probably more since it is a playlist, right?');
            return;
        }

        let nameVal = document.getElementById('playlistName').value;
        let data = {};
        data[nameVal] = playListSongs;

        $.ajax({
            url: urlMod + 'api/playlist/',
                method: "POST",
                dataType: "json",
                contentType: "application/json; charset=utf-8",
                data: JSON.stringify(data),
                success: function (data) {
                    document.getElementById('playlistName').value = '';
                    me.loadPlaylistListings();
                }
            });
    }

    deletePlaylist(playlistName) {
        let me = this;
        $.ajax(
            {
                url: urlMod + 'playlisting/delete/' + playlistName,
                method: "GET",
                dataType: "json",
                complete: function (data) {
                    pl.resetPlaylist(false);
                    me.loadPlaylistListings();
                }
            });
    }

    loadPlaylistListings() {
        let me = this;
        $.ajax(
            {
                url: urlMod + 'api/playlist/',
                method: "GET",
                dataType: "json",
                success: function (data) {
                    me.setList(data);
                }
            });
    }

    fetchTunerData() {
        let me = this;
        $.ajax(
        {
            url: urlMod + 'tunerdata',
            method: "GET",
            dataType: "json",
            success: function (data) {                
                tunerData = data;
                me.setNukeList();
            }
        });
    }

    setNukeList() {
        if (document.querySelector("#nukeListContainer")) {

            let listingContainer = document.getElementById('nukeListContainer');
            listingContainer.innerHTML = '';
            let str = '';

            for (var key in tunerData) {
                if (tunerData[key].nuke) {
                    let song = allSongs.get(key);
                    if (song) {
                        str += "<div class='NukeListRow'><div id='nuke_" + key + "'>" + song.title + "</div><div class='btn btn-success btn-sm' id='deNuke_" + key + "'>Denuke</div></div>";
                    }
                }
            }
            listingContainer.innerHTML = str;
        }
    }

    setList(data) {
        let listingContainer = document.getElementById('playlistsListing');
        let str = '';
        let playlistSelect = document.getElementById('playerQuickAddToPlaylist');
        playlistSelect.length = 0;

        for (var i = 0; i < data.length; i++) {            
            let name = data[i].replace('.\\playlist_', '').replace('.json', '');
            var option = document.createElement("option");
            option.text = name;
            playlistSelect.options.add(option);

            str += "<div class='playlistRow'><div class='btn btn-success btn-sm' id='" + name + "'>" + name +
                "</div> <div class='playlistLink' id='delete_" + name + "'>Delete</div>" +
                "<div class='playlistLink' id='edit_" + name + "'>Edit</div> </div>";

        }
        listingContainer.innerHTML = str;
    }

    loadPlaylist(playlistId) {
        this._loadPlaylistAjax(encodeURIComponent(playlistId), pl.filterToPlaylist);
    }

    // If a playlist or single song is chosen
    loadSpecial() {
        var list = {};
        list.List = [];

        document.getElementById("clearPlaylist").style.animation = 'none';
        debugger;
        allSongs.keys().forEach(e => {
            list.List.push(e);
        });

        pl.filterToPlaylist(list);
    }

    loadPlaylistForEdit(playlistId) {
        document.getElementById("playlistName").value = decodeURIComponent(playlistId);
        this._loadPlaylistAjax(playlistId, this.setPlaylistCheckboxes);
    }

    setPlaylistCheckboxes(playlistContent) {
        for (var id of playlistContent.List) {
            let checkbox = document.getElementById(id);
            if(checkbox != null) {
                checkbox.checked = true;
                this.moveInPlayList(checkbox);
            }           
        }        
    }

    _loadPlaylistAjax(playlistId, callback) {
        let me = this;
        $.ajax({
            url: urlMod + 'playlisting/' + playlistId,
            method: "GET",
            dataType: "json",
            success: function (data) {
                callback.apply(me, [data]);
            }
        });
    }

    moveInPlayList(element) {
        let checkedSong = null;
        let divCheckedSong = null;
        if (element.type === 'checkbox') {
            checkedSong = element;
            divCheckedSong = checkedSong.parentElement;
        } else {
            divCheckedSong = element;
            checkedSong = divCheckedSong.firstChild;
        }
        let container = divCheckedSong.parentElement;
        let firstSong = container.firstChild;
        if (checkedSong.checked) {
            //move to the top
            container.insertBefore(divCheckedSong, firstSong);

        } else {
            //move to the bottom of checked items
            let songItemDiv = divCheckedSong.nextSibling;

            while (songItemDiv != null) {
                if (!songItemDiv.firstChild.checked) {
                    container.insertBefore(divCheckedSong, songItemDiv);
                    break;
                }
                songItemDiv = songItemDiv.nextSibling;
            }
        }

    }
}

// PlayLibrarian sort of wrapper around the player (left side).
class PlayLibrarian {
    allSongs = null;
    keys = [];
    songIndex = 0;
    currentSong = null;

    constructor() {
        this.allSongs = allSongs;
        this.keys = Array.from(this.allSongs.keys());
    }

    load() {
        this._buildList();
    }

    resetPlaylist(startPlayer) {
        currentSong = null;

        this.keys = Array.from(this.allSongs.keys());
        this.songIndex = 0;

        this._clearChecks(false);

        this.makePlaylist();
        this.getNextSong(true);

        if (!startPlayer) {
            let player = document.getElementById("visiblePlayer");
            player.pause();
        }
    }

    filterToPlaylist(playlistSongs) {
        pl.keys = playlistSongs.List;

        pl.makePlaylist();
        pl.getNextSong(true);
    }

    makePlaylist() {
        var radioPlayMode = document.querySelector('input[name="sortMode"]:checked').id;

        this.songIndex = 0;

        if (radioPlayMode === 'shuffle') {

            this._shuffle();
        }
        else {
            this._sortNewest();
        }
        let str = '';

        var tempKeys = [];

        this.keys.forEach(s => {
            
            let song = this.allSongs.get(decodeURIComponent(s));
            if (song) {

                // skip songs on the nuke list.
                if (tunerData == null || !tunerData[s]) {
                    tempKeys.push(s);

                    //str += "<div class='PlaylistItem'>" + song.title + " - " + song.artist + "<img width='32px' height='32px' src='" + urlMod + "content/nuke.png' /></div>";
                    str += "<div class='PlaylistItem'>" + song.title + " - " + song.artist + "</div>";
                }

            } else {
                var audio = new Audio(urlMod + 'content/boom.mp3');
                audio.play();
            }
        });

        this.keys = tempKeys;

        document.getElementById("playlist").innerHTML = str;
    }

    getNextSong(dontIncrement) {
        let player = document.getElementById("visiblePlayer");
        if (this.allSongs !== null && this.allSongs.size > 0) {

            let lastSongIndex = this.songIndex;

            if (!dontIncrement) {
                this.songIndex++;
            }

            if (this.keys.length <= this.songIndex) {
                this.songIndex = 0;
            }

            $('.PlaylistItem:nth-child(' + (lastSongIndex + 1) + ')').removeClass('NowPlaying');

            let currentSongElement = $('.PlaylistItem')[this.songIndex];
            if (currentSongElement) {
                $(currentSongElement).addClass('NowPlaying');
                //currentSong.scrollIntoView({ behavior: "smooth", block: "center" });
                currentSongElement.scrollIntoView();

                currentSong = this.allSongs.get(decodeURIComponent(this.keys[this.songIndex].toString()));
                document.title = "Playing: " + currentSong.title + " - " + currentSong.artist;
                
                player.src = urlMod + "api/playlist/" + decodeURIComponent(this.keys[this.songIndex].toString());
            }
        }
    }

    getPreviousSong() {
        let player = document.getElementById("visiblePlayer");
        if (this.allSongs !== null && this.allSongs.size > 0) {
            let lastSong = this.songIndex;

            this.songIndex--;

            if (this.songIndex < 0) {
                this.songIndex = this.keys.length - 1;
            }

            //PlaylistItem
            $('.PlaylistItem:nth-child(' + (lastSong + 1) + ')').removeClass('NowPlaying');
            //**gk
            currentSong = $('.PlaylistItem:nth-child(' + (this.songIndex + 1) + ')');
            if (currentSong) {
                currentSong.addClass('NowPlaying');

                currentSong.get(0).scrollIntoView();

                currentSong = this.allSongs.get(decodeURIComponent(this.keys[this.songIndex].toString()));
                document.title = "Playing: " + currentSong.title + " - " + currentSong.artist;

                player.src = urlMod + "api/playlist/" + decodeURIComponent(this.keys[this.songIndex].toString());
            }
        }
    }

    nukePlayingSong() {
        //debugger;
        if (currentSong != null) {
            let nukeSongKey = this.keys[this.songIndex].toString();
            
            if(tunerData[nukeSongKey]) {
                return;
            }

            //AJAX kill song on server
            let nukeTune = '{"' + nukeSongKey + '": { "nuke": true }}';            

            $.ajax({
                url: urlMod + 'tuner/save',
                method: "POST",
                dataType: "json",
                contentType: "application/json; charset=utf-8",
                data: nukeTune,
                success: function (data) {
                    var audio = new Audio(urlMod + 'content/boom.mp3');
                    audio.play();

                    // remove the song from the main playlist
                    pl.getNextSong(true);

                    // reload the nuke list
                    manager.fetchTunerData();

                }
            });
            
        }
        
    }

    fetchMetaData(artist, title) {
        document.getElementById("triviabox").innerHTML = '';
        title = encodeURIComponent(title);

        if (artist && title) {
            $.ajax({
                url: `${urlMod}songinfo/${artist}/${title}`,
                method: "get",
                dataType: "json",
                contentType: "application/json; charset=utf-8",
                success: function (data) {                
                    if (data) {

                        var infoDiv = document.getElementById("triviabox");

                        infoDiv.innerHTML = data.Content;
                    }
                }
            });
        }
    }

    toggleEditorVisibility() {
        let button = document.getElementById("showAllSongs");

        if (button.innerText === "Show All Songs") {
            button.innerText = "Hide All Songs";
        } else {
            button.innerText = "Show All Songs";
        }
    }

    _shuffle() {

        var currentIndex = this.keys.length, temporaryValue, randomIndex;

        // While there remain elements to shuffle...
        while (0 !== currentIndex) {

            // Pick a remaining element...
            randomIndex = Math.floor(Math.random() * currentIndex);
            currentIndex -= 1;

            // And swap it with the current element.
            temporaryValue = this.keys[currentIndex];
            this.keys[currentIndex] = this.keys[randomIndex];
            this.keys[randomIndex] = temporaryValue;
        }
    }

    _sortNewest() {
        //Get temporary array of keys and indexes.
        var i = 0;
        var keyWip = [];

        for (const key of this.keys) {
            var item = allSongs.get(key);
            keyWip.push({
                key: key,
                date: Date.parse(item.date),
            });
        }

        // Get keys sorted by allSongs.date
        keyWip.sort((a, b) => a.date < b.date ? 1 : -1); 

        //Set this.keys to result
        this.keys = keyWip.map(k => (k.key));
               
    }

    _clearChecks(checked) {
        document.querySelectorAll('.PlayListEditorRow input[type=checkbox]').forEach(c => c.checked = checked);
    }
}

//Event handling section
let pl = null;
let manager = null;

window.addEventListener('load', (event) => {

    pl = new PlayLibrarian();
    manager = new PlayListManager();

    if (document.getElementById("ishidden") && document.getElementById("ishidden").value === "False") {
        manager.fetchTunerData();     //includes nukelist
        manager.loadPlaylistListings();
    }

    if (localStorage.getItem("playerVolume")) {
        var level = localStorage.getItem("playerVolume");        
        var playa = document.getElementById("visiblePlayer");
        playa.volume = level;
    }

    // Play one song without playlist
    if (document.querySelector("#playlistListing")) {
        document.getElementById("playlistListing").addEventListener("click", function (event) {

            if (event.target.type === "submit") {
                let x = {};
                x["List"] = [event.target.dataset.id];
                pl.filterToPlaylist(x);
            } else {
                manager.moveInPlayList(event.target);
            }
        });
    }

    // Play all selected songs without playlist
    if (document.querySelector("#playSelected")) {
        document.getElementById("playSelected").addEventListener("click", function (event) {

            document.getElementById("clearPlaylist").style.animation = 'none';

            if (event.target.type === "submit") {
                var list = {};
                list.List = [];

                document.querySelectorAll(".PlayListEditorRow input:checked").forEach(e => {
                    if (e.parentElement.style.display !== "none") {
                        list.List.push(e.id);
                    }
                });

                pl.filterToPlaylist(list);
            } else {
                manager.moveInPlayList(event.target);
            }
        });
    }

    if (document.querySelector("#selectAll")) {
        document.getElementById("selectAll").addEventListener("click", function (event) {
            // select/unselect all visible 
            let checkState = event.target.checked;

            document.querySelectorAll(".PlayListEditorRow").forEach(e => {
                let checkbox = e.getElementsByTagName("input")[0];
                if (e.style.display === "block") {
                    checkbox.checked = checkState;
                }
            });
        });
    }

    if (document.querySelector("#visiblePlayer")) {

        document.getElementById("visiblePlayer").addEventListener("ended", function (event) {
            pl.getNextSong();
        });

        document.getElementById("visiblePlayer").addEventListener("volumechange", (event) => {
            localStorage.setItem("playerVolume", event.target.volume);
        }); 
    }

    if (document.querySelector("#shuffle")) {
        document.getElementById("shuffle").addEventListener("click", function (event) {
            pl.makePlaylist();
            pl.getNextSong(true);
        });
    }

    if (document.querySelector("#sortChrono")) {
        document.getElementById("sortChrono").addEventListener("click", function (event) {
            pl.makePlaylist();
            pl.getNextSong(true);
        });
    }

    if (document.querySelector("#next")) {
        document.getElementById("next").addEventListener("click", function (event) {
            pl.getNextSong();
        });
    }

    if (document.querySelector("#back")) {
        document.getElementById("back").addEventListener("click", function (event) {
            pl.getPreviousSong();
        });
    }

    if (document.querySelector("#createPlaylist")) {
        document.getElementById("createPlaylist").addEventListener("click", function (event) {
            manager.buildPlaylist();
            $('#editPlaylistContainer').show();
            $('#allSongsContainer').show();
        });
    }

    if (document.querySelector("#showAllSongs")) {
        document.getElementById("showAllSongs").addEventListener("click", function (event) {
            let button = event.target;
            if (button.innerText === "Show All Songs") {
                manager.buildPlaylist();
                button.innerText = "Hide All Songs";
                $('#allSongsContainer').show();
            } else {
                button.innerText = "Show All Songs";
                $('#allSongsContainer').hide();
            }
        });
    }

    if (document.querySelector("#playlistSongFilter")) {
        document.getElementById("playlistSongFilter").addEventListener("keyup", function (event) {
            manager.filterPlaylist();
        });
    }
     
    document.querySelectorAll(".filtersControls input").forEach(c => c.addEventListener("click", function (event) {
        manager.filterPlaylist();
        })
    );

    if (document.querySelector("#savePlaylist")) {
        document.getElementById("savePlaylist").addEventListener("click", function (event) {
            manager.savePlaylist();
        });
    }

    if (document.querySelector("#cancelSavePlaylist")) {
        document.getElementById("cancelSavePlaylist").addEventListener("click", function (event) {
            $('#editPlaylistContainer').hide();
            $('#allSongsContainer').hide();
            pl.toggleEditorVisibility();
            document.getElementById("playlistName").value = "";
        });
    }

    if (document.querySelector("#playlistName")) {
        document.getElementById("playlistName").addEventListener("keydown", function (e) {
            if (e.ctrlKey || e.altKey) {
                e.preventDefault();
            } else {
                var key = e.keyCode;
                var shift = e.shiftKey;
                if (!((key === 8) || (key === 9) || (key === 32) || (key === 46) || (key >= 35 && key <= 40) || (shift === false && key >= 48 && key <= 57) || (key >= 65 && key <= 90))) {
                    e.preventDefault();
                }
            }
        });
    }

    if (document.querySelector("#playlistsListing")) {
        document.getElementById("playlistsListing").addEventListener("click", function (event) {

            let playlistId = event.target.id;
            if (playlistId.startsWith("delete_")) {
                manager.deletePlaylist(playlistId);
            } else if (playlistId.startsWith("edit_")) {
                playlistId = playlistId.replace("edit_", "");
                manager.buildPlaylist();
                $('#editPlaylistContainer').show();
                $('#allSongsContainer').show();
                manager.loadPlaylistForEdit(playlistId);
                pl.toggleEditorVisibility();
            } else {    
                document.getElementById("clearPlaylist").style.animation = 'none';
                manager.loadPlaylist(playlistId);
            }
        });
    }

    if (document.querySelector("#clearPlaylist")) {
        document.getElementById("clearPlaylist").addEventListener("click", function (event) {
            event.target.style.animation = 'none';
            pl.resetPlaylist(true);
        });
    }

    if (document.querySelector("#addNukeList")) {
        document.getElementById("addNukeList").addEventListener("click", function (event) {
            pl.nukePlayingSong();
        });
    }

    if (document.querySelector("#fetchMeta")) {
        document.getElementById("fetchMeta").addEventListener("click", function (event) {
            if (currentSong) {
                pl.fetchMetaData(currentSong.artist, currentSong.title);
            }
        });
    }

    // load up the song list first time
    if (document.getElementById("playerAuto").value === "True") {
        manager.loadSpecial()
    }
});