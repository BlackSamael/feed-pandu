# Feed Pandu - OAKS take-home submission

Unity 2022.3 LTS (or Unity 6 LTS) WebGL build, Supabase for parent login and saved progress.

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

- `docs/ai-chat/` - exported sessions, one file per work session, named `01-setup`, `02-gameplay`, and so on.
- Screenshots of the parts that matter are in the same folder if an export was not possible.

## 3 decisions where I did not take the AI's first suggestion

There was no need for not taking the ai suggestion. It worked  perfectly and gave me all the necessary details only, through which I was able to complete the whole assignment.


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
