Level configuration format

Coordinates use the pixel dimensions declared by `canvas` and are scaled to the game board.

Required entries:
canvas=width,height
start=x,y
trajectory=xVelocity,yVelocity
delay=seconds
target=x,y

Repeat this entry for each rectangular obstacle, using its top-left and bottom-right corners:
obstacle=x1,y1,x2,y2

Trajectory values are pixels per second. Decimal values use a dot.
