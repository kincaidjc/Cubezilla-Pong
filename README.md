# Cubezilla Pong

**Cubezilla Pong** is a Pong-inspired arcade game built in Unity with C# as my final project for the Unity Junior Programmer Pathway.

What began as a simple Pong-style project grew into a complete game featuring progressive Cubezilla power states, state-swapping walls, an AI opponent, a high-speed Power Shot mechanic, scoring, visual and audio effects, and a complete match loop.

## Play Cubezilla Pong

**Version 1.0 is playable on itch.io:**

https://kincaidjc.itch.io/cubezilla-pong

## Gameplay

Cubezilla progresses through increasingly powerful states as the paddles return it:

- Green
- Yellow
- Blue
- Purple

The upper and lower walls can store and exchange these states with Cubezilla, changing the state and speed of the rally.

Successfully returning Purple activates a high-speed **Power Shot**. A Power Shot that reaches the opponent's goal is worth **3 points**, while successfully blocking one awards the defender **1 point** and extinguishes the shot.

The first player to **15 points** wins.

## Controls

- **W / S** to move the player paddle
- **Up / Down Arrow Keys** also control the player paddle

## Project Highlights

- Player versus AI gameplay
- Progressive Cubezilla power states
- State-swapping arena walls
- Purple comet state
- High-speed Power Shot mechanic
- Special Power Shot scoring and defensive block scoring
- Layered Trail Renderer effects
- Custom Particle System block effect
- State-based audio feedback
- Win/loss and restart flow
- Web build and browser release

## Programming Concepts

Cubezilla Pong was developed as a practical application of the object-oriented programming concepts covered in the Unity Junior Programmer Pathway.

The project includes examples of:

- **Inheritance** through the Cubezilla/GameCubezilla and Paddle/PlayerPaddle/AiPaddle class relationships
- **Polymorphism** through specialized gameplay behavior in derived classes
- **Encapsulation** of gameplay state, scoring, movement, and Power Shot behavior
- **Abstraction** through reusable methods and shared base-class behavior

Development also involved Unity physics, collision handling, UI, particle effects, audio, debugging, playtesting, balancing, Git/GitHub source control, and Web builds.

## Development Journal

The `Documentation` folder contains four development-journal entries covering the project from initial planning through Version 1.0:

1. **Devlog 01** - Initial project setup and early implementation
2. **Devlog 02** - Building the core playable game loop
3. **Devlog 03** - Power Shot development and reaching feature completion
4. **Devlog 04** - Final balance, audio, Web build, publishing, and course completion

## Project Origins

Cubezilla predates Cubezilla Pong.

The idea originally grew out of the **Mod the Cube** challenge earlier in my Unity learning path. I later brought Cubezilla back for the Junior Programmer final project and developed the original exercise into a complete arcade game.

## Development Tools

- Unity
- C#
- Visual Studio
- Git
- GitHub

## Generative AI Disclosure

Generative AI was used as a learning and programming assistant during development, primarily for explanations, debugging help, and documentation assistance.

Game design, implementation, integration, playtesting, balancing, debugging decisions, and the final project direction were completed by the developer.

## Version

**Cubezilla Pong Version 1.0**

Version 1.0 is feature complete and publicly playable.

## What's Next

Cubezilla Pong will remain the completed foundation for future Cubezilla experiments while development moves on to new projects and continued Unity/C# learning.
