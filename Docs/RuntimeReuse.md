# Runtime reuse pass
- Collected pickups immediately return to a run-local bounded pool. Uncollected pickups and obstacles return when their street is recycled.
- Active lists are unregistered before releasing objects, so a recycled transform cannot accidentally be handled by an old tile.
- Resident references are cleared at tile recycle; pending dialogue is cleared if its resident is removed.
- Night lights are disabled beyond a quality-dependent range and on low quality.
- Impact particles can finish after a crash instead of remaining frozen.
## Test in Unity
1. Run beyond 960 m and continue through several origin shifts. Check the hierarchy under Generated world > Inactive market objects and inspect the Profiler for GC allocations, object count and CPU spikes.
2. Collect coins continuously, miss some, and revisit each obstacle type on pooled tiles. No collected object should remain visible or register twice.
3. Restart several times and inspect memory and the Console. Pools are owned by the generated world and destroyed at restart.
4. Compare quality modes at night and confirm the effect disappears after a crash.
This change has not been profiled or executed in Unity here. It reduces object construction by reuse; actual frame-rate gain is not yet measured.
