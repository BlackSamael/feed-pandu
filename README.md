# Feed Pandu - OAKS take-home submission

Unity 6000.0.66f2 LTS WebGL build, Supabase for parent login and saved progress.

## Live link

- Game: https://blacksamael.github.io/feed-pandu/
- Built with: Unity 6000.0.66f2, WebGL, IL2CPP, Gzip + decompression fallback

## Two test parent logins

- Parent 1: dev@yopmail.com / 123456
- Parent 2: devtest@yopmail.com / 123456

(Each has its own saved progress. Both are ordinary email/password accounts in the same Supabase project.)

## Code repository

- https://github.com/BlackSamael/feed-pandu

## AI chat history

- https://chatgpt.com/s/cx_6b28b9299564819195e65aafb8f517bb
- https://chatgpt.com/share/6b28b86a-4e20-83ee-a7f4-e90c37def80f

## 3 decisions where I did not take the AI's first suggestion

- *UI built in C# instead of prefabs.* The AI's plan assumed prefabs wired in the editor. I built every screen from code (Assets/Scripts/UI/), so the layout is generated from shared constants and the whole game stays reviewable as source.
- *No Supabase SDK.* The AI kept reaching for packages and plugins. I call the REST API directly with UnityWebRequest, which kept the dependency count at zero and made the one login bug a two-line URL fix.
- *Portrait, one progress row per parent.* Fixed 540x1080 canvas rather than a responsive layout, because the game is played on a phone; and progress keyed per parent account rather than per child.


## Known issues

- Known for you already: the layout is tuned for a portrait phone; a very wide desktop window shows empty space at the sides.
- Known for you already: there is no sound yet.

## What I would do with 2 more days, in priority order

1. Add Sounds in the game
2. a level curve above 5, and a parent dashboard with per-day history.
3. offline play with a queued save, and an animation pass on Pandu.
4. Saved login, to help the parent to not login again and again.
5. Improved UI.

## Actual time spent

- 12 hours
- 1 hour AI plan
- 1 hour setup
- 1 hour backend setup
- 6 hours complete gameplay with fixes
- 2 hours deployment
- 1 hour README

---

### For reviewers: how to run it

- Open the live link on a phone or a desktop browser (portrait is the intended shape).
- Sign in with one of the two test accounts above, or press "Create a parent account" to make your own.
- Progress is stored per account in Supabase (`public.progress`), so closing the tab and signing back in keeps the stars and the round you were on.
