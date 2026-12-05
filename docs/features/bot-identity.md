# Bot Identity

The bot's nickname and presence come from the configuration.

## Nickname

1. On start, the bot sets its nickname in every configured guild.
2. Guilds with a configured nickname get that nickname.
3. Guilds without a configured nickname get their nickname reset, so the bot shows its username.
4. If setting or resetting the nickname fails, a "nickname failed" entry is logged in the guild's critical log channel.

## Presence

1. The status and the activities are set once for the whole bot and apply to all guilds.
2. The status is one of Discord's online states.
3. Each activity has a name and a type.
