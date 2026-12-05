# Logging

The bot posts moderation events of a guild into the guild's log channels.

## Log channels

Each guild can have two log channels:

| Channel | Events |
|---|---|
| Default | User joined, user left |
| Critical | Message deleted, messages bulk deleted, message edited, user banned, user unbanned, user timed out, timeout failed, spam deletion failed, sync failed, nickname failed, feedback failed |

Guilds without log channels are skipped silently. No error is raised.

Only events in guilds are logged. Direct messages are ignored.

## Language

Log texts use the language set for the guild. English and German are supported. Without a setting, English is used.

## Log entry format

1. Each log entry is an embed with the title `Log - <time>`. The time is the time of the log in UTC.
2. A user is shown as their nickname, or their username without a nickname, followed by a mention of the user.
3. A field longer than Discord allows is split into several fields with the same heading.
4. If an entry has more fields or more text than one Discord message allows, it is split across several messages.
5. A message without text is shown as "no text".

## Message cache

1. The bot remembers messages it receives while it runs, up to 300 per channel. The oldest messages are dropped first.
2. The bot's own messages are not remembered.
3. The cache is lost on restart. Older messages are not loaded.
4. Deleted and edited messages show their content only if they are in the cache.

## Events

### Message deleted
1. Shows the author, the channel and the content.
2. Shows the file names of the attachments, if there are any.
3. If the message is not in the cache, the entry says that the content is unknown and names the channel.

### Messages bulk deleted
1. Shows the number of deleted messages that were in the cache, their authors and the channel.
2. Shows the content of each of these messages, one per line, with attachment file names in brackets.
3. If some messages were not in the cache, a separate field shows how many.

### Message edited
1. Edits without text and edits that do not change the text are ignored.
2. Edits of the bot's own messages are ignored.
3. Shows the author, the original text, the new text and a link to the message.
4. In the new text, words that were added or moved are bold.
5. Shows when the original message was sent, as an absolute and a relative time.
6. If the message is not in the cache, the entry says that the original text cannot be loaded. It still shows the author, the new text and the link. The message is then added to the cache, so later edits show the change.

### User joined
1. Shows the user and the age of the account.
2. The age is shown in hours below one day, in days below one year, and in years above.

### User left
Shows the user.

### User banned
1. Shows the user, in red.
2. If the ban was copied from another guild by ban sync, the entry names that guild.

### User unbanned
1. Shows the user, in red.
2. If the unban was copied from another guild by ban sync, the entry names that guild.

### User timed out
Shows the user, in red. Only timeouts given by the bot are logged. Timeouts given by moderators are not logged.

### Timeout failed
Shows the user and the reason the timeout failed, in red.

### Spam deletion failed
Shows the user, the channel and the reason the deletion failed, in red.

### Sync failed
Logged in the guild where the ban or unban sync failed. Shows the user, the original guild and the reason, in red.

### Nickname failed
Shows the nickname the bot tried to set and the reason, in red. If the bot tried to reset its nickname, the entry says that the nickname could not be reset, with the reason.

### Feedback failed
Shows the user who sent the feedback and the reason, in red. The feedback text is not shown.
