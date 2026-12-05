# Feedback

Users send feedback to the guild's team with a slash command.

## Command

1. `/feedback` is available only in guilds with a configured feedback channel.
2. On start, the bot adds the command to these guilds and removes it from all other configured guilds.
3. If the command is used while no feedback channel is configured, the user gets a private notice that feedback is not available.

## Sending

1. The command opens a form with one required text field of up to 4,000 characters.
2. On submit, the bot posts the feedback to the feedback channel.
3. The post starts with "Feedback from", followed by the user and the date in UTC. The feedback always names the user.
4. The text is split at word borders into numbered parts of up to 1,000 characters.
5. The post does not ping anyone.
6. The user gets a private thank-you notice.

## Failures

If the feedback cannot be posted:
1. The user gets a private notice that the feedback could not be sent.
2. A "feedback failed" entry is logged in the guild's critical log channel.

## Language

Command, form and notices use the language set for the guild. English and German are supported. Without a setting, English is used.
