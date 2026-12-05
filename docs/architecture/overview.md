# Architecture Overview

## Hosts

Each host is a separate bot with its own Discord token. A host picks the features it runs.

| Host | Features |
|---|---|
| GuildGuard | Logging, Anti-Spam, Ban Sync, Bot Identity |
| GuildTools | Voice Channels, Feedback, Bot Identity |
| EggBot | Image Commands, Bot Identity |
| Test | All features, for manual testing on Discord |

GuildGuard, GuildTools and EggBot run as Docker containers, one compose file per host.

## Projects

Each feature lives in its own project. A feature project offers one registration method that adds all its services and handlers to a host.

| Project | Content | Depends on |
|---|---|---|
| Core | Configuration, presence, shared embed and language helpers | none |
| Logging | Logging, message cache | Core |
| BotIdentity | Bot Identity nickname | Core, Logging |
| AntiSpam | Anti-Spam | Core, Logging |
| BanSync | Ban Sync | Core, Logging |
| Voice | Voice Channels | Core |
| Feedback | Feedback | Core, Logging |
| Images | Image Commands | Core |

Each feature project has a matching test project.

## Layers

Within a feature project:
1. Repositories hold all access to Discord and to in-memory caches.
2. Services hold the feature logic and use repositories.
3. Gateway handlers and interaction modules receive Discord events and call services. They never use repositories directly.

## Configuration

### Settings file
`appsettings.json` holds all settings that are not secret:

1. Presence: status and activities of the bot.
2. Guilds: a list of configured guilds. Each guild has:
   - id and name
   - language for texts
   - nickname of the bot
   - default log channel and critical log channel, optional, shared by both bots
   - guard section: honeypot channel, anti-spam exception prefixes
   - tools section: voice trigger channel, rename allowed, voice delete delay, feedback channel

### Secrets
The bot token is never stored in `appsettings.json` or anywhere in the repository.

1. Local runs: .NET user secrets, key `Discord:Token`. Loaded in the Development environment.
2. Docker: environment variable `Discord__Token`, loaded by the compose file from a `.env` file that exists only on the server. Each deploy folder has a `.env.example` as a template.
