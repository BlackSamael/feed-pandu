# Capturing the AI chat history

OAKS wants "exports or screenshots of the key parts", and the README has to point at "the part of your AI chat where it happened". Log each session as you go and you never have to reconstruct it.

## Log every session

Run Codex inside `script`, which saves the whole terminal conversation to a file:

```bash
mkdir -p docs/ai-chat
script -q docs/ai-chat/01-setup.log codex
```

Type `exit` when the session ends. Repeat with `02-gameplay.log`, `03-deploy.log`. `script` is on macOS and Linux; on Windows use `Start-Transcript` in PowerShell, or screenshot the Codex window as you go. If you use Codex in a browser, export the conversation from its menu.

## Mark the moments you will cite

When you decide against the AI's suggestion, say so in the chat in one line, for example: "I am not doing that: with the plate model a child has to press Feed, otherwise nobody can ever overshoot." Note the time. That sentence is what the README's "what I did instead" points at.

## Fill this table as you go

| # | Decision | AI suggested | What I did | Why | File / commit | Chat file + time |
|---|----------|--------------|------------|-----|---------------|------------------|
| 1 |          |              |            |     |               |                  |
| 2 |          |              |            |     |               |                  |
| 3 |          |              |            |     |               |                  |

## Where genuine decisions will come up

- The plate-and-Feed commit versus feeding straight from a tap.
- Building the UI from code versus accepting the AI's prefab and scene structure.
- Round order: a fixed 1..5 climb versus a shuffled session.
- One progress row per parent versus one row per child.
- Anything the AI proposes that adds a package, a plugin or an asset download.
