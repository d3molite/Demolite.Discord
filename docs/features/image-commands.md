# Image Commands

Users edit the newest image in a channel with slash commands. The bot posts the edited image.

## Commands

The commands are available in every configured guild.

| Command | Effect | Works on |
|---|---|---|
| `/waaw` | Mirrors the left half onto the right half | any image |
| `/woow` | Mirrors the right half onto the left half | any image |
| `/haah` | Mirrors the top half onto the bottom half | any image |
| `/hooh` | Mirrors the bottom half onto the top half | any image |
| `/reverse` | Plays the animation backwards | animations only |
| `/gifspeed factor` | Changes the playback speed | animations only |
| `/needsmorejpeg` | Makes the image look badly compressed | any image |
| `/mandala [slice]` | Builds a mandala from one eighth of the image | any image |
| `/memeify text [grid]` | Builds a name meme grid from the image halves | any image |
| `/squoosh [scale] [strength]` | Squeezes the image with content aware scaling | any image |
| `/squooshing [scale] [strength]` | Animates the squeezing step by step | still images only |
| `/undo` | Removes the newest edited image of the bot | edited images of the bot |

## Finding the image

1. The bot looks at the last 10 messages in the channel, newest first.
2. In each message it checks all attachments and all embed images, in order.
3. The first image found is used.
4. Supported formats: JPG, JPEG, PNG, BMP, WebP and GIF.

## Limits

1. Images larger than 25 MB are not downloaded.
2. Animations with more than 300 frames are rejected.
3. Images with a side longer than 10,000 pixels are not read.
4. Images wider than 1920 pixels are scaled down to 1920 pixels wide, keeping the aspect ratio.

## Effects

### Mirror
1. One half of the image is flipped and drawn over the other half.
2. Animations are mirrored frame by frame.

### Reverse
1. The frames play in reverse order.
2. Each frame keeps its own display time.

### Gif speed
1. The factor is between 0.1 and 10. A factor above 1 makes the animation faster, below 1 slower.
2. Each frame's display time is divided by the factor.
3. If a frame's display time would drop below 20 ms, frames are left out instead, so the animation still gets faster by the factor.
4. Frames shown shorter than 20 ms count as 100 ms, as browsers play them.

### Needs more JPEG
1. The image is scaled down to a quarter of its height and back up, which makes it blurry.
2. The colors get 25% more saturation.
3. The image gets strong JPEG compression artifacts.
4. Animations get the same effect on every frame.

### Mandala
1. The image is cropped to a centered square. Its side is the shorter edge of the image.
2. The two center lines and the two diagonals cut the square into 8 slices around the center. The slices are numbered clockwise, starting top left of the vertical center line:
   ```
    \ 1 | 2 /
     \  |  /
    8 \ | / 3
   -----+-----
    7 / | \ 4
     /  |  \
    / 6 | 5 \
   ```
3. The user picks the slice with the option `slice`, from 1 to 8. Without it, slice 1 is used.
4. The slice is mirrored across its diagonal. This fills the quarter of the square that contains the slice.
5. The quarter is rotated by 90, 180 and 270 degrees around the center to fill the other three quarters.
6. Animations are processed frame by frame.

### Memeify
1. The option `text` is required and has at most 20 characters. The option `grid` (German: `raster`) is 2, 3 or 4. Without it, 3 is used.
2. The image is cut into a left half and a right half. The text is cut into a first half and a second half. With an odd number of letters, the middle letter goes to the second half.
3. A mirrored half shows its image flipped horizontally and its text reversed.
4. Each panel puts two halves side by side and shows the matching caption below the image. The caption is written without a space between the halves.
5. Panels, shown for the text "donald" (halves "don" and "ald", mirrored "nod" and "dla"):

   | Panel | Left | Right | Caption |
   |---|---|---|---|
   | A | left | right | donald |
   | B | left | left | dondon |
   | C | right | right | aldald |
   | D | left | mirrored left | donnod |
   | E | mirrored right | right | dlaald |
   | F to P | the other 11 combinations of left, right, mirrored left and mirrored right | | |

6. Grid 2 shows A, B in the first row and D, E in the second row.
7. Grid 3 shows A, B, C in the first row and D, E in the second row. The other 4 places get 4 different panels picked at random from F to P.
8. Grid 4 shows A to E first, then F to P in random order.
9. Captions are black text on a white bar below each panel. The font is Bebas Neue, which shows all letters as capitals. A caption that is too wide for its panel is drawn smaller until it fits.
10. Each panel image has a white border of 10 pixels, so neighboring images are 20 pixels apart.
11. The whole grid, including the borders, is at most 2000 pixels wide.
12. Animations are processed frame by frame. All panels play together.

### Squoosh
1. One squoosh pass removes rows and columns of the least noticeable pixels, so width and height shrink by a percentage. Then the image is stretched back to its original size.
2. The option `scale` is 1 to 100. Without it, 25 is used. A pass removes `scale ÷ 2` percent, so 100 removes 50 percent.
3. The option `strength` is 1 to 10. Without it, 2 is used.
4. Still images get `strength` passes, each removing `scale ÷ 2` percent.
5. Animations get 2 passes per frame, each removing `scale ÷ 2` percent. The strength does not apply to animations.

### Squooshing
1. Only still images are accepted.
2. The image is first scaled down to at most 640 pixels wide, keeping the aspect ratio.
3. The first frame is the unchanged image.
4. Every following frame applies one more squoosh pass to the frame before it. A pass removes `scale ÷ 2 ÷ 10` percent.
5. There are `strength × 40` squooshed frames after the first frame.
6. Each frame is shown for 50 ms.
7. The animation plays once and stops on the last frame.
8. If the GIF is larger than the guild's upload limit, it is built again with fewer frames. Each pass then removes more, so the image is squeezed by the same amount in the end:

   | Try | Squooshed frames | A pass removes |
   |---|---|---|
   | 1 | `strength × 40` | `scale ÷ 2 ÷ 10` percent |
   | 2 | `strength × 20` | `scale ÷ 2 ÷ 5` percent |
   | 3 | `strength × 10` | `scale ÷ 2 ÷ 2.5` percent |

9. If the third try is still too large, the user gets the notice that the result is too large.
10. The upload limit is the one Discord sends with the command. It depends on the guild's boost level.

### Undo
1. Anyone can use `/undo`.
2. The bot looks at the last 10 messages in the channel, newest first.
3. It removes the newest message that the bot posted as the result of an image command and that has an image attached. Other messages of the bot are skipped.
4. Each `/undo` removes one image. Running it again removes the next older one.
5. The user gets a private notice that the image was removed.

## Output

1. Animated images, including animated WebP, are posted as GIF. `/squooshing` always posts a GIF.
2. Still images keep their format. WebP becomes PNG. `/needsmorejpeg` always posts still images as JPG. `/memeify` always posts still images as PNG.
3. The edited image is posted publicly in the channel.

## Notices

The user gets a private notice when:
1. no image is found in the last 10 messages
2. the image is larger than 25 MB or has more than 300 frames
3. the command needs an animated image and the image is not animated, or the command needs a still image and the image is animated
4. the gif speed factor is outside 0.1 to 10, the mandala slice is outside 1 to 8, the memeify grid is outside 2 to 4, the squoosh scale is outside 1 to 100 or the squoosh strength is outside 1 to 10
5. the image cannot be downloaded or read
6. the result is too large to post
7. the result cannot be posted for another reason
8. `/undo` finds no edited image of the bot in the last 10 messages
9. `/undo` cannot remove the image

## Language

Commands and notices use the language set for the guild. English and German are supported. Without a setting, English is used.
