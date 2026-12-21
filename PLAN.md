# Feed Pandu - build plan (Unity WebGL)

Deadline: **Mon 21 Dec 2026, 10:23 IST** (48 hours from the assessment email of Sat 19 Dec 10:23 IST).
Full plan with the Codex prompts: the PDF that came with this zip.

## The stack, and why

Unity WebGL build (what you already know) + Supabase for parent login and saved progress + GitHub Pages for the live link. No npm, no JS SDK: Supabase is called with `UnityWebRequest` against its REST API, so the whole backend is four HTTP calls you can read in `SupabaseBackend.cs`.

## Order of work (target 2 hours 30)

1. 0:00-0:20 Unity Hub, 2022.3 LTS (or Unity 6 LTS) with **WebGL Build Support**, open this project, menu **Feed Pandu > 1. Create Main Scene**, press Play (LOCAL MODE).
2. 0:20-0:45 Supabase project, run the SQL in `docs/SETUP.md`, turn email confirmation off, paste URL + anon key into `BackendConfig.cs`, sign in for real.
3. 0:45-1:45 Game pass with Codex: prompt in the PDF. Keep `GameRules.cs` pure.
4. 1:45-2:10 **Feed Pandu > 2. Apply WebGL Settings**, **3. Build WebGL to docs/**, push, turn on Pages, open on your phone.
5. 2:10-2:30 Two test parent accounts, README sections, AI chat exports, email.

## Cut list if the clock runs out

Keep: login, five rounds, saved progress, live link, README.
Cut first: the panda animation, the "Take one back" button, the child-name field, the done screen (end the session back on the dashboard).

## What WebGL costs you

A Unity WebGL build is several megabytes of WebAssembly before your own content, and the first load on a phone over mobile data is slow compared with a plain web page. The build here is small because there are no textures, no audio files and no packages: all art is drawn in code (`Art.cs`), so the build is essentially engine + a few scripts. Read the size the build prints and time the first load on your phone; put both numbers in the README rather than guessing. Compression is Gzip with decompression fallback so any static host works.
