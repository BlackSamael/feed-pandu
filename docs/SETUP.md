# Setup: from zip to live link

Free services only, no card. Budget about 40 minutes the first time.

## 0. What you create yourself

Three things, and only these three: a Supabase project (login + progress), a GitHub repository (code + the WebGL build Pages serves), and the two test parent accounts you send to OAKS.

## 1. Open the project

1. Install Unity Hub, then Unity **2022.3 LTS** (or Unity 6 LTS). In the install, tick **WebGL Build Support** under "Add modules for the editor".
2. Unity Hub: **Add project from disk**, pick this folder. If it offers to upgrade the project version, accept.
3. Menu **Feed Pandu > 1. Create Main Scene**. This writes `Assets/Scenes/Main.unity` and adds it to Build Settings. The scene stays empty on purpose: `App.cs` builds the whole game at runtime, so there is nothing to wire.
4. Press **Play**. You should see the login card with a yellow "LOCAL MODE" banner: with no keys yet, login and progress stay on the device. Play a round to check the loop.

## 2. Supabase: login and progress

1. Create a project at supabase.com (free plan), region closest to you.
2. **SQL Editor**, run this once:

```sql
create table if not exists public.progress (
  user_id uuid primary key references auth.users(id) on delete cascade,
  child_name text default '',
  total_stars int default 0,
  rounds_completed int default 0,
  bananas_fed int default 0,
  sessions_completed int default 0,
  session_rounds_done int default 0,
  last_played_at text,
  updated_at timestamptz default now()
);

alter table public.progress enable row level security;

create policy "own progress row"
  on public.progress
  for all
  using (auth.uid() = user_id)
  with check (auth.uid() = user_id);
```

3. **Authentication > Providers > Email**: keep Email on and turn **Confirm email** OFF. With it on, a new account has no session until the address is confirmed, which makes the two test logins awkward.
4. **Project Settings > API**: copy the **Project URL** and the **anon / public** key into `Assets/Scripts/Backend/BackendConfig.cs`. Never paste the `service_role` key there: everything in a WebGL build is public.
5. Press Play again. The yellow banner should be gone and the same email/password now creates a real account. After a round, **Table Editor > progress** should show the row.

## 3. Build for the web

1. Menu **Feed Pandu > 2. Apply WebGL Settings**: Gzip compression with decompression fallback, IL2CPP, high stripping, active target switched to WebGL.
2. Menu **Feed Pandu > 3. Build WebGL to docs/**. The build lands in `docs/` and the console prints its size.
3. Or from a terminal:

```bash
# macOS
"/Applications/Unity/Hub/Editor/<version>/Unity.app/Contents/MacOS/Unity" \
  -quit -batchmode -projectPath "$PWD" \
  -executeMethod FeedPandu.EditorTools.ProjectBootstrap.BuildWebGL

# Windows (PowerShell)
& "C:\Program Files\Unity\Hub\Editor\<version>\Editor\Unity.exe" `
  -quit -batchmode -projectPath "$PWD" `
  -executeMethod FeedPandu.EditorTools.ProjectBootstrap.BuildWebGL
```

## 4. Put it on the internet (GitHub Pages)

1. Create a public repository, commit everything except `Library/` (the `.gitignore` handles that).
2. Push. In the repo: **Settings > Pages**: Source "Deploy from a branch", branch `main`, folder `/docs`. Save.
3. After a minute the URL is `https://<user>.github.io/<repo>/`. Open it on your phone.
4. Add an empty `.nojekyll` file inside `docs/` so Pages serves every file as-is.
5. Rebuild: `git add docs && git commit && git push`; Pages updates itself.

Hosting note: Pages serves the right content types and costs nothing, but it will not set `Content-Encoding` headers. That is why the build uses **decompression fallback**: the loader unpacks the `.gz` files itself, so the same build also works on Netlify Drop, Cloudflare Pages or Firebase Hosting untouched.

## 5. Two test parent accounts

1. On the live link press **Create a parent account** and sign up twice, e.g. `parent.one@...` and `parent.two@...`, with real-looking passwords.
2. Play one round on each so both accounts have a progress row.
3. Put both pairs in the README and in the submission email.

## 6. Before you submit

- Open the live link on a phone over mobile data and time the first load.
- Sign out, sign back in, confirm stars and the round number are still there.
- Check the README's three decisions resolve to real files, commits and chat references.
- Reply in the same thread to `jagruthi@oaks.guru` with the link, the logins and the repo.
