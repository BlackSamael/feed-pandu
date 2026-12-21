# Feed Pandu - OAKS take-home submission

Unity 2022.3 LTS (or Unity 6 LTS) WebGL build, Supabase for parent login and saved progress.

## Live link

- Game: TODO - https://<your-github-username>.github.io/<repo>/ (GitHub Pages, `main` branch, `/docs` folder)
- Built with: Unity TODO_VERSION, WebGL, IL2CPP, Gzip + decompression fallback

## Two test parent logins

- Parent 1: TODO_EMAIL_1 / TODO_PASSWORD_1
- Parent 2: TODO_EMAIL_2 / TODO_PASSWORD_2

(Each has its own saved progress. Both are ordinary email/password accounts in the same Supabase project.)

## Code repository

- TODO - public repo link (or shared with the reviewers' addresses)

## AI chat history

- `docs/ai-chat/` - exported sessions, one file per work session, named `01-setup`, `02-gameplay`, and so on.
- Screenshots of the parts that matter are in the same folder if an export was not possible.

## 3 decisions where I did not take the AI's first suggestion

Fill each row from your own session. Point at the file and, where you can, the commit hash and the chat file plus timestamp.

### 1. TODO_SHORT_TITLE
- What the AI suggested: TODO
- What I did instead: TODO
- Why: TODO
- Where: `TODO_FILE` / commit `TODO_HASH` / `docs/ai-chat/TODO_FILE` at TODO_TIME

### 2. TODO_SHORT_TITLE
- What the AI suggested: TODO
- What I did instead: TODO
- Why: TODO
- Where: `TODO_FILE` / commit `TODO_HASH` / `docs/ai-chat/TODO_FILE` at TODO_TIME

### 3. TODO_SHORT_TITLE
- What the AI suggested: TODO
- What I did instead: TODO
- Why: TODO
- Where: `TODO_FILE` / commit `TODO_HASH` / `docs/ai-chat/TODO_FILE` at TODO_TIME

## Known issues

- TODO: what breaks, then numbered repro steps.
- Example format: "The plate keeps the last banana after a round ends on a slow connection. 1) Sign in. 2) Feed the right number. 3) Press Feed twice quickly. 4) The second press is ignored, which looks like a stuck button."
- Known for you already: the layout is tuned for a portrait phone; a very wide desktop window shows empty space at the sides.
- Known for you already: there is no sound yet.

## What I would do with 2 more days, in priority order

1. TODO - e.g. sound and voice prompts for pre-readers (WebGL audio unlocked on first tap).
2. TODO - e.g. a level curve above 5, and a parent dashboard with per-day history.
3. TODO - e.g. offline play with a queued save, and an animation pass on Pandu.

## Actual time spent

- TODO hours TODO minutes in total, including setup, the game, deployment and this README. (Rough split: TODO)

---

### For reviewers: how to run it

- Open the live link on a phone or a desktop browser (portrait is the intended shape).
- Sign in with one of the two test accounts above, or press "Create a parent account" to make your own.
- Progress is stored per account in Supabase (`public.progress`), so closing the tab and signing back in keeps the stars and the round you were on.
