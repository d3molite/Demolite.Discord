# Reactions

The bot reacts to messages that contain certain words, either with an emoji or with a reply.

## Entries

Each guild can have a list of reaction entries. An entry has:
1. a trigger text
2. a reply text, an emoji, or both
3. a chance in percent, from 0 to 100

The emoji is either a standard emoji or a custom guild emoji.

An entry with neither a reply text nor an emoji is ignored. A warning is written to the console on start.

## Matching

1. The bot checks every message in a guild. Messages from bots, including itself, are ignored.
2. An entry matches when its trigger appears anywhere in the message text, ignoring upper and lower case.

## Choosing an entry

1. The bot rolls one number per message.
2. An entry passes the roll with exactly its chance. An entry with chance 0 never passes, an entry with chance 100 always passes.
3. Of the matching entries that pass, the one with the lowest chance is used.
4. If several of those have the same chance, one of them is picked at random.
5. The bot reacts at most once per message.

## Reacting

1. An entry with only an emoji adds the emoji as a reaction to the message.
2. An entry with only a reply text answers with the text as a direct reply to the message. The author is notified like for any reply.
3. An entry with both picks one of the two at random.
4. If the reaction or the reply fails, nothing else happens.

## Bots

EggBot offers this feature. The bot needs the Message Content intent, which Discord does not grant to GuildTools because of its size.
