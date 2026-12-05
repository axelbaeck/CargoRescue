# Validations

## Rope Validation

To validate that the rope follows Hooke's law, a separate validation script was implemented. The theoretical distances between the vertices are calculated at the start of the game using the following equation:

**ℓ = ℓ₀ + nmg/k**

where ℓ₀ is the rest length, n is the number of movable vertices supported by the spring, m is the vertex mass, g is the gravitational acceleration, and k is the spring constant.

After allowing the rope to reach equilibrium, pressing **V** measures the distances between consecutive vertices and prints both the measured and theoretical values to the Unity Console.

The measured distances agreed closely with the theoretical values. As expected, the distance was largest at the top of the rope and gradually decreased towards the bottom, since the upper links support more weight.

These results demonstrate that the static behaviour of the rope agrees well with Hooke's law.

This validation may be validated by the project-validator by pressing V in the game when the rope has reached equilibrium.
