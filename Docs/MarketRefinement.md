# Market refinement and score checks
- Four reusable street variants now include alternating plaster/limestone surfaces, painted shutters, small shutter handles, individual fruit in pottery bowls and varied awning colours.
- Coin rotation has a separate 360-degree clock; the oscillation clock no longer causes a visible rotation reset.
- Double points applies to distance and ordinary coins and coin bags, rather than ordinary coins alone. Distance bonus respects the remaining duration within a frame.
- Imported player animations stop when paused. Audio alone does not identify a placeholder model as a real actor.
## Verify in Unity
1. Pull main and choose Hara Run > Validate Prototype Assets. Check for zero errors, including the new score cases.
2. Choose Hara Run > Play Prototype and start a run. Collect a multiplier: distance and coin score should both increase at twice the normal rate while active. Check a coin bag and expiry.
3. Pause an imported character, resume, and check its animation. Inspect coin spin across at least 10 seconds.
4. Inspect storefronts, awnings and fruit on each of the four street variants, then Hara Run > Check Obstacles and Pickups while in Play mode.
These are verification instructions, not evidence of a completed Unity run. The existing generic human meshes are still placeholders for licensed cast assets.
