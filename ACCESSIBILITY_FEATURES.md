# Connect Four - Accessibility Features

## Overview
This Connect Four game has been enhanced with comprehensive accessibility features to ensure that all users, including those with disabilities, can enjoy playing the game.

## Accessibility Features Implemented

### 1. Screen Reader Support
- **ARIA Live Regions**: Real-time announcements for game state changes
  - Announces each move: "Player X placed a piece in column Y, row Z"
  - Announces turn changes: "Now it's Player X's turn"
  - Announces game outcomes: "Player X Wins! Game over."
  - Announces errors: When a column is full or other issues occur

- **Semantic HTML**: Proper use of semantic elements
  - `<main>` role for the game container
  - `<nav>` for column controls
  - `<section>` for game status
  - Proper heading hierarchy with `<h1>`

- **ARIA Labels**: Descriptive labels for all interactive elements
  - Each column button includes information about:
    - Column number
    - Number of spaces remaining
    - Full column status

### 2. Keyboard Navigation
- **Full Keyboard Support**:
  - Tab through column buttons sequentially
  - Press Enter or Space to drop a piece
  - All interactive elements are keyboard accessible
  - Proper tab order from top to bottom

- **Focus Indicators**:
  - Clear 3px blue outline when elements receive focus
  - 2px offset for better visibility
  - Maintained across all interactive elements

### 3. Visual Enhancements
- **High Contrast Support**:
  - Increased border widths in high contrast mode
  - Enhanced focus outlines (4px in high contrast)
  - Clear color distinctions between game pieces

- **Color Considerations**:
  - Not relying solely on color to convey information
  - Text labels and announcements supplement visual cues
  - Customizable colors through component parameters

- **Visual Feedback**:
  - Button hover states with elevation
  - Active button states
  - Disabled button styling with reduced opacity
  - Winner announcement with celebration animation
  - Column numbers displayed on each button

### 4. Motion Preferences
- **Reduced Motion Support** (`prefers-reduced-motion`):
  - Disables all animations for users who prefer reduced motion
  - Includes:
    - Button transitions
    - Piece drop animations
    - Winner celebration animation
  - Static experience without compromising functionality

### 5. Responsive Design
- **Mobile Friendly**:
  - Scales appropriately on smaller screens
  - Touch-friendly button sizes
  - Readable text at all viewport sizes

- **Flexible Layout**:
  - Centered game board
  - Adapts to different screen sizes
  - Maximum width constraints for readability

### 6. Game State Indicators
- **Move Counter**:
  - Displays total moves played
  - Updates in real-time
  - Visible to all users

- **Current Turn Indicator**:
  - Clear display of whose turn it is
  - Updates after each move
  - Uses ARIA live region for screen reader announcements

- **Error Messages**:
  - Clear, actionable error messages
  - Announced to screen readers
  - Visually distinct with alert styling

- **Win State Announcements**:
  - Assertive ARIA live region for immediate announcement
  - Visual celebration with animation (respecting motion preferences)
  - Clear win/tie messages

### 7. Button Enhancements
- **Column Buttons**:
  - Display both emoji and text
  - Column numbers for clarity
  - Disabled when game is over
  - Dynamic ARIA labels based on column state

- **Reset Button**:
  - Only visible when game ends
  - Clear label: "Reset the game and start over"
  - Keyboard accessible
  - Visual feedback on interaction

## WCAG 2.1 Compliance

This implementation addresses the following WCAG 2.1 criteria:

### Level A
- ✅ 1.3.1 Info and Relationships
- ✅ 2.1.1 Keyboard
- ✅ 2.1.2 No Keyboard Trap
- ✅ 2.4.1 Bypass Blocks
- ✅ 2.4.3 Focus Order
- ✅ 4.1.2 Name, Role, Value

### Level AA
- ✅ 1.4.3 Contrast (Minimum)
- ✅ 2.4.6 Headings and Labels
- ✅ 2.4.7 Focus Visible
- ✅ 3.2.3 Consistent Navigation
- ✅ 3.2.4 Consistent Identification

### Level AAA Features
- ✅ 2.3.3 Animation from Interactions (motion preferences)
- ✅ 2.5.5 Target Size (large, touch-friendly buttons)

## Testing Recommendations

### Screen Reader Testing
- **Windows**: NVDA or JAWS
- **macOS**: VoiceOver
- **Mobile**: TalkBack (Android) or VoiceOver (iOS)

### Keyboard Testing
1. Use Tab to navigate between controls
2. Use Shift+Tab to navigate backwards
3. Use Enter or Space to activate buttons
4. Verify focus is always visible
5. Ensure no keyboard traps exist

### Visual Testing
1. Test with browser zoom at 200%
2. Test with high contrast mode enabled
3. Test with custom colors
4. Verify on multiple screen sizes

### Motion Testing
1. Enable "prefers-reduced-motion" in OS settings
2. Verify all animations are disabled
3. Confirm functionality remains intact

## Additional Features Beyond Tutorial

The following features were added beyond the original Microsoft Learn tutorial:

1. **Screen Reader Announcements**: Complete live region implementation
2. **Keyboard Navigation**: Full keyboard support with proper focus management
3. **ARIA Labels**: Dynamic, context-aware labels for all controls
4. **Move Counter**: Visual and announced move tracking
5. **Column Status**: Information about spaces remaining in each column
6. **Responsive Design**: Mobile and desktop optimization
7. **Motion Preferences**: Respect for user motion preferences
8. **High Contrast Support**: Enhanced visibility in high contrast mode
9. **Semantic HTML**: Proper document structure and landmarks
10. **Enhanced Visual Feedback**: Hover states, focus indicators, and animations

## Browser Compatibility

Tested and compatible with:
- Chrome/Edge (latest)
- Firefox (latest)
- Safari (latest)
- Mobile browsers

## Future Improvements

Potential enhancements for even better accessibility:
- Sound effects with volume control
- Configurable speech rate for announcements
- Undo/redo functionality
- Save game state
- Multiple difficulty levels
- Color blind mode presets

## Resources

- [WCAG 2.1 Guidelines](https://www.w3.org/WAI/WCAG21/quickref/)
- [ARIA Authoring Practices](https://www.w3.org/WAI/ARIA/apg/)
- [WebAIM Resources](https://webaim.org/)
