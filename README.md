# Validations

## Rope Validation

To validate that the rope follows Hooke's law, a separate validation script was implemented. The theoretical distances between the vertices are calculated at the start of the game using the following equation:

**ℓ = ℓ₀ + nmg/k**

where ℓ₀ is the rest length, n is the number of movable vertices supported by the spring, m is the vertex mass, g is the gravitational acceleration, and k is the spring constant.

After allowing the rope to reach equilibrium, pressing **V** measures the distances between consecutive vertices and prints both the measured and theoretical values to the Unity Console.

The measured distances agreed closely with the theoretical values. As expected, the distance was largest at the top of the rope and gradually decreased towards the bottom, since the upper links support more weight.

These results demonstrate that the static behaviour of the rope agrees well with Hooke's law.

This validation may be validated by the project-validator by pressing V in the game when the rope has reached equilibrium.


## Drone Physics Validation

A separate validation script was implemented to verify the physical behaviour of the drone. The theoretical thrust is calculated using the equation:

F = mg / cos(θ)

By pressing B, the drone's current altitude, theoretical thrust and actual applied thrust are printed to the Unity Console.

The drone can be tested at different tilt angles without pressing W or S to verify that the thrust increases appropriately and compensates for the reduced vertical thrust component.

This validation may be validated by the project-validator by pressing B in the game when applying one of the arrowkeys.


## Force and Breaking Limit Validation

A separate validation script was implemented to verify the tension in the top link of the rope. The theoretical force is calculated using the equation:

F = (nm + M)g

- n: Number of vertices
- m: Mass of a vertice
- M: Total mass of the cargo attached
- g: Gravitational constant

The total mass of the attached crates is obtained dynamically from the list of attached boxes. By pressing N when the rope is in equilibrium, the theoretical and measured forces are printed to the Unity Console, allowing them to be compared with the force displayed on the screen.

The breaking mechanism can be validated by increasing the tension in the rope and checking that individual links only break when their calculated force exceeds the specified breaking limit of 2000 N.

This validation may be validated by the project-validator by pressing N in the game when the rope has reached equilibrium.


## Wave Validation

The waves are continiouslt validated trough a separate function, the waves are created using the formula

A = 2pi/lambda* x - (2pi*ft).
 
 - A: aplitude
 - lambda : wavelenght
 - f: frequency
 - t: time

 The Game validates the wave by locking on to a single vertice and tracking its position. Then recording the max and min values for the amplitude. The period *(1/f)* is validated by tracking when the vertice is passing trough y=0 (planes own cordinates) with a direction up, then tracking the time until it completes its next pass trough Y=0 with a direction up.