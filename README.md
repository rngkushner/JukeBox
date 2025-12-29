Welcome to Project Wurlitzer! This pet project of mine was created as an alternative to music apps that are more focused on getting you to subscribe to their streaming music rather than letting you enjoy your own music.
I have a vast collection of MP3s I keep on my computer, so I wrote a way to play, organize and tag them.

Equally important, the project was created to keep my development skills sharp. C#, ASP.NET, JavaScript, AI interaction and API development are incorporated into this project as it has grown and evolved over the years.

To run: 
1. You'll need a Brave Search API account and put the key into Utilities\JSONClient.cs CLIENT_KEY field
2. Create your own secret key in the Controllers\HomeController\Login method
3. In the web config change this key <add key="MusicPath" value="C:\your music file path\"/>
  You can either point it to your computer's Music folder, which will also require you granting IIS access to that folder (the web application pool's identity). (I don't remember if that is required to run under Visual Studio)
  Or you can create a folder under your app (e.g. c:\inetpub\wwwroot\jukebox\MyMusicFolder) and put your mp3s there.


Other notes: 
1. The jquery and bootstrap files are local because I want this app to be able to run when internet access is unavailable.
2. The Crawler functionality is incomplete. It was intended to crawl the music directories and keep the library up to date.
3. The Add song to playlist functionality is also incomplete. It's way lower priority. Same with the "Denuke" functionality.
