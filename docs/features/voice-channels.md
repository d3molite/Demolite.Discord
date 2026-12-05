# Voice Channels

Users join a trigger channel and get their own voice channel. Empty channels are deleted after a delay.

## Configuration

Set per guild:

| Setting | Purpose |
|---|---|
| Trigger channel | Joining it creates a new channel. New channels are placed in its category. |
| Rename allowed | Enables the rename button. Without a value, renaming is disabled. |
| Delete delay | Seconds an empty channel waits before it is deleted. Defaults to 60. |

The rename texts use the language set for the guild. English and German are supported. Without a setting, English is used.

## Create

1. A user joins the trigger channel.
2. The bot creates a voice channel named `<number> | <username>` in the trigger's category.
3. The number is the lowest number not used by another created channel in the guild. Two users joining at the same time never get the same number.
4. If renaming is allowed, the bot posts the rename message with a rename button in the channel's text chat.
5. The bot moves the user into the new channel.
6. If the user leaves before the move, the empty channel is deleted after the delay.

## Delete

1. When the last user leaves a created channel, its deletion is scheduled after the delay.
2. When a user joins the channel before the delay ends, the deletion is cancelled.
3. When the delay ends, the channel is deleted only if it is still empty.

## Rename

1. A user clicks the rename button.
2. Only users who are currently in the channel can rename it. Others get a private notice.
3. A form opens with the current name, without the number.
4. The name must have at least 1 character.
5. On submit, the check from step 2 runs again. The channel is renamed to `<number> | <name>`. The number cannot be changed.
6. The user gets a private notice that the channel was renamed.
7. A channel can be renamed at most twice in 10 minutes. After that, the user gets a private notice to try again later and the name is not changed.
8. If Discord rejects the rename, the user gets a private notice that the rename failed.

## Restart recovery

1. On start, the bot reads which users are in which voice channels.
2. Every voice channel in the trigger's category whose name starts with `<number> | ` is treated as a created channel. This includes channels created by hand with such a name.
3. Recovered channels that are empty get their deletion scheduled after the delay.
