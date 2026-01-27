# Overview
This project simulates the **Flocking** behaviour in animals such as birds and fish using the classic Boids algorithm.

The simulation supports real-time switching between CPU and GPU execution, allowing direct performance comparison between both approaches.
## Rules
- ### Seperation
  The force that seperates a boid from it's nearby boids to avoid crowding and collision
- ### Cohesion
  The force that steer the boids towards the avg. center of the flock keeping flock together
- ### Alignment
  The force that aligns a boid towards the avg. direction of its nearby boids for smooth group movement

# Technical Overview
- Architected to support realtime switch between CPU & GPU simulations
- It uses SIMD (Single Instruction Multiple Data) layout to optimize and improve cache efficiency and parallel processing
- GPU implementation uses compute shaders to update boids in parallel resulting in 60+ FPS with a count of 40k+ boids
- Same behavior logic shared between CPU and GPU implementations for fair comparison

# Tools & Tech
- Unity 6.2
- Visual Studio
- Compute Shaders (HLSL)
- C#

# Test Device Specifications
- CPU: AMD Ryzen 5 5500U
- GPU: AMD Radeon Graphics (Vega 7)
- RAM: 8 GB
