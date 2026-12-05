# Architecture Overview

## Hosts

Each host is a separate bot with its own Discord token. A host picks the features it runs.

| Host | Features |
|---|---|
| GuildGuard | Logging, Anti-Spam, Ban Sync, Bot Identity |
| GuildTools | Voice Channels, Feedback, Reactions, Bot Identity |
| EggBot | Image Commands, Reactions, Bot Identity |
| Test | All features, for manual testing on Discord |

GuildGuard, GuildTools and EggBot run as Docker containers, one compose file per host.

## Projects

Each feature lives in its own project. A feature project offers one registration method that adds all its services and handlers to a host.

| Project | Content | Depends on |
|---|---|---|
| Core | Configuration, presence, shared embed and language helpers, slash command registration | none |
| Logging | Logging, message cache | Core |
| BotIdentity | Bot Identity nickname | Core, Logging |
| AntiSpam | Anti-Spam | Core, Logging |
| BanSync | Ban Sync | Core, Logging |
| Voice | Voice Channels | Core |
| Feedback | Feedback | Core, Logging |
| Images | Image Commands | Core |
| Reactions | Reactions | Core |

Each feature project has a matching test project.

## Layers

Within a feature project:
1. Repositories hold all access to Discord and to in-memory caches.
2. Services hold the feature logic and use repositories.
3. Gateway handlers and interaction modules receive Discord events and call services. They never use repositories directly.

## Slash command registration

1. Each feature provides the slash commands it needs for a guild. A feature can provide none, depending on the guild's settings.
2. Core collects the commands of all features of the host.
3. When the bot connects to a configured guild, Core replaces all of the bot's commands in that guild with the collected commands in one request.
4. Commands a feature no longer provides are removed by this replacement.
5. If the replacement fails, the error is written to the console.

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
   - reactions: a list of entries with trigger, reply text, emoji and chance

### Secrets
The bot token is never stored in `appsettings.json` or anywhere in the repository.

1. Local runs: .NET user secrets, key `Discord:Token`. Loaded in the Development environment.
2. Docker: environment variable `Discord__Token`, loaded by the compose file from a `.env` file that exists only on the server. Each deploy folder has a `.env.example` as a template.
