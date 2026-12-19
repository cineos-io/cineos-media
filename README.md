# CINEOS for your film library

[CINEOS](https://cineosio.com) reads films for the feeling they leave, not for what they are about. This repository brings that into the film library you already run: Kodi, Jellyfin, and Plex through Kometa.

Nothing here needs an account or a key. Everything reads only what a film's public page on cineosio.com already shows, plus TMDB and IMDb ids to match your library. No TMDB text, posters or images come from CINEOS.

## Kodi: what it does to you

`kodi/context.cineos` adds **What it does to you (CINEOS)** to the context menu of any film in your library. It opens a short card:

- what the film does to you, in one line
- five readings in plain words (for example "leaves its ending open")
- four films that rhyme with it, each with the reason

Install (Kodi 19 or later): zip the `context.cineos` folder, then in Kodi go to Add-ons → Install from zip file. The film needs a TMDB or IMDb id in your library.

## Jellyfin: a link and feeling collections

`jellyfin/Jellyfin.Plugin.Cineos` (Jellyfin 10.10) adds:

- a **CINEOS** link on every film with a TMDB id
- a scheduled task, **Build CINEOS collections**, that gathers the films you own into collections that share a feeling, such as "Films that feel like a long quiet afternoon". A collection is made only when at least three of its films are in your library. It runs weekly, or on demand from Dashboard → Scheduled Tasks.

Build and install:

```
cd jellyfin/Jellyfin.Plugin.Cineos
dotnet build -c Release
```

Copy `bin/Release/net8.0/Jellyfin.Plugin.Cineos.dll` into a folder named `CINEOS` inside your server's `plugins` folder, then restart Jellyfin.

## Plex and Jellyfin with Kometa

`kometa/cineos.yml` holds the same six feeling collections, keyed by TMDB id. Add it to your Kometa config:

```yaml
libraries:
  Movies:
    collection_files:
      - url: https://raw.githubusercontent.com/cineos-io/cineos-media/main/kometa/cineos.yml
```

## MDBList

Four of the collections are also public lists on MDBList, ready for any tool that reads MDBList (Kometa, Riven, Overseerr and others):

- [Films that feel like a long quiet afternoon](https://mdblist.com/lists/akshayjoyinfo/films-that-feel-like-a-long-quiet-afternoon)
- [Films where everyone has their reasons](https://mdblist.com/lists/akshayjoyinfo/films-where-everyone-has-their-reasons)
- [Films about being alone in a big world](https://mdblist.com/lists/akshayjoyinfo/films-about-being-alone-in-a-big-world)
- [Films that are hard to sit through and hard to forget](https://mdblist.com/lists/akshayjoyinfo/films-that-are-hard-to-sit-through-and-hard-to-forget)

## What CINEOS serves

- `https://cineosio.com/api/platform/v1/card?tmdb_id=1398`: one film's card
- `https://cineosio.com/api/platform/v1/collections`: the feeling collections
- `https://cineosio.com/film/tmdb/1398`: a film's page by its TMDB id

All three are readable without a key and limited per address. For more, see [cineosio.com/connect](https://cineosio.com/connect).

## Licence

MIT. See `LICENSE`.
