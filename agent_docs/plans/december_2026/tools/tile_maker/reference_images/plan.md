---
status: Done
---

# GOAL
Add the ability to include up to five reference images in the tile maker to give additional context to the image generator.

# Acceptance Criteria
1. The Tile Maker panel contains a button "Edit Reference Images"
2. If any reference images are defined, the count is shown in the button text, such as "Edit Reference Images (1)"
3. Clicking this button brings up a new window with five rows
    - each row has the following:
        - a text box to paste the absolute path of an image
        - a text box to include instructions about what this image is for
        - a image preview to show the image once a path has been set
    - the window contains a checkbox "Use Existing Image as Context" which, if checked, uses the next free slot
        - save the image to a temp folder so there's a path to provider
4. When an image is generated, if reference images are included it passes those reference into the imagegen skill
## Research and context
TileMakerForm owns the last snapped bitmap and the lifetime of the generation directory. CodexImage starts the generator in that directory.

## Implementation plan
Keep five editable slots for the session. Stage PNG snapshots per request, insert the existing tile into the first unused slot when selected, and pass each staged path with its instructions.

## Testing plan
Inspect the staged PNG pixels, slot ordering, capacity and generated request. Exercise the editor controls and run the Tile Maker tests and repository checks.
