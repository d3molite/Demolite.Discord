# Image Commands

Users edit the newest image in a channel with slash commands. The bot posts the edited image.

## Commands

The commands are available in every configured guild.

| Command | Effect | Animated only |
|---|---|---|
| `/waaw` | Mirrors the left half onto the right half | no |
| `/woow` | Mirrors the right half onto the left half | no |
| `/haah` | Mirrors the top half onto the bottom half | no |
| `/hooh` | Mirrors the bottom half onto the top half | no |
| `/reverse` | Plays the animation backwards | yes |
| `/gifspeed factor` | Changes the playback speed | yes |
| `/needsmorejpeg` | Makes the image look badly compressed | no |
| `/mandala [slice]` | Builds a mandala from one eighth of the image | no |
| `/memeify text [grid]` | Builds a name meme grid from the image halves | no |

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

## Output

1. Animated images, including animated WebP, are posted as GIF.
2. Still images keep their format. WebP becomes PNG. `/needsmorejpeg` always posts still images as JPG. `/memeify` always posts still images as PNG.
3. The edited image is posted publicly in the channel.

## Notices

The user gets a private notice when:
1. no image is found in the last 10 messages
2. the image is larger than 25 MB or has more than 300 frames
3. the command needs an animated image and the image is not animated
4. the gif speed factor is outside 0.1 to 10, the mandala slice is outside 1 to 8, or the memeify grid is outside 2 to 4
5. the image cannot be downloaded or read
6. the result is too large to post
7. the result cannot be posted for another reason

## Language

Commands and notices use the language set for the guild. English and German are supported. Without a setting, English is used.
