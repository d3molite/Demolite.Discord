# Anti-Spam

The bot detects users who repeat the same message, gives them a timeout and deletes the repeated messages.

## Tracked messages

1. The bot tracks the last 10 messages of each user, per guild.
2. Messages older than 5 minutes are no longer tracked.
3. Messages that start with one of the guild's exception prefixes are not tracked.
4. The bot's own messages are not tracked. Messages of other bots and of moderators are tracked like all others.

## Detection

A user is detected as spamming when one of these is true:
1. More than 5 tracked messages have the same text.
2. More than 5 tracked messages have the same attachments. Attachments are the same when their file names and file sizes match.
3. More than 5 tracked messages have the same sticker.
4. The user posts any message in the guild's honeypot channel.

## Punishment

1. After detection, the bot waits 2 seconds to catch further messages of the same spam.
2. The user gets a timeout of 3 days. The timeout is logged in the critical log channel.
3. If the timeout fails, the failure is logged in the critical log channel.
4. The bot deletes the repeated messages: all tracked messages that match the detected text, attachments or sticker.
5. Matching messages that arrive while the punishment runs are deleted as well.
6. For honeypot detection, the bot deletes the message in the honeypot channel and all tracked messages with the same text, attachments or sticker as that message.
7. If deleting fails, the failure is logged in the critical log channel.
8. Only one punishment runs per user and guild at a time.
