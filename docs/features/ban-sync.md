# Ban Sync

Bans and unbans in one configured guild are copied to all other configured guilds.

The name of the original guild is its name in Discord. If Discord cannot provide it, the name from the configuration is used.

## Ban

1. A user is banned in a configured guild. This includes bans given by the bot.
2. The bot bans the user in every other configured guild.
3. The audit log reason is "Ban Sync from" followed by the name of the original guild. If the original ban has a reason, it is added after the guild name. Reasons longer than Discord allows are cut off at the limit.
4. Synced bans delete no message history.
5. A synced ban does not start another sync.

## Unban

1. A user is unbanned in a configured guild.
2. The bot unbans the user in every other configured guild.
3. The audit log reason is "Unban Sync from" followed by the name of the original guild.
4. A synced unban does not start another sync.

## Logging

1. Every guild logs its own ban or unban. See the logging feature.
2. Synced bans and unbans name the original guild.
3. If copying to a guild fails, a "sync failed" entry is logged in the critical log channel of the guild where it failed. It shows the user, the original guild and the reason, in red.
4. If that entry cannot be logged either, the failure is only written to the console.
