# Overview
This project simulates the **Flocking** behaviour in animals such as birds and fish using local rules created by **Craig Reynolds**.

The simulation supports real-time switching between CPU and GPU execution, allowing direct performance comparison between both approaches.
## Rules
- ### Seperation
  The force that seperates a boid from it's nearby boids to avoid crowding and collision
- ### Cohesion
  The force that steer the boids towards the avg. center of the flock keeping flock together
- ### Alignment
  The force that aligns a boid towards the avg. direction of its nearby boids for smooth group movement

# Features
- ### Obstacle Avoidance (CPU Only)
<img src="screenshots/boid_obstacle_avoid.gif" alt="obstacle-avoid-gif">

- ### Follow Mouse Cursor
<img src="screenshots/boid_target_follow.gif" alt="cursor-follow-gif">

# Technical Overview
- Supports realtime switch between CPU & GPU simulations
- It uses S.O.A (Structure of Arrays) layout to optimize and improve cache efficiency and parallel processing
- GPU implementation uses compute shaders to update boids in parallel
- Same behavior logic implemented between CPU and GPU implementations for fair comparison
- Instanced rendering is being used in both CPU and GPU implementations
- Spatial partitioning and obstacle avoidance are currently available only on CPU implementation

# Current Performance
| Title | CPU | GPU |
| :--- | :---: | :---: |
| Boids Count | 2,000 | 50,000 |
| FPS  | 60 (~16 ms) | 60 (~16 ms) |

> ### Test Device Specifications
> - CPU: AMD Ryzen 5 5500U
> - GPU: AMD Radeon Graphics (Vega 7)
> - RAM: 8 GB

# Future Improvements
- Obstacle avoidance (GPU)
- Spatial Partioning (GPU)

# Tools & Tech
- C#
- Compute Shaders (HLSL)
- Unity 6.2
- Visual Studio
