# Breakout - Data Persistence Project

**Unity Version:** 6.3 LTS (6000.3.27f1)

## Project Description
A Breakout-style game developed for Unity's Junior Programmer Pathway, Mission 7. The player controls a paddle, launches a ball, and destroys bricks to earn points.

This project demonstrates data persistence between scenes and game sessions.

## Features
- Start Menu with player name entry.
- Player name carries into the gameplay scene.
- Score increases as bricks are destroyed.
- High score and player name are saved using JSON.
- Saved records remain available after closing and reopening the game.

## Controls
- **Left / Right Arrow Keys:** Move the paddle.
- **Spacebar:** Launch the ball.
- **Start Button:** Begin the game after entering a name.

## Data Persistence
The game uses `DontDestroyOnLoad()` to preserve player information between scenes.

High-score information is saved using Unity's JSON serialization and `Application.persistentDataPath`, allowing records to persist between sessions.

## How to Play
1. Open the Menu scene.
2. Enter your player name.
3. Click Start.
4. Use the arrow keys to control the paddle.
5. Press Spacebar to launch the ball.
6. Destroy bricks and try to beat the saved high score.

## Development
Created as part of Lindenwood University's Scripting for Games coursework using Unity 6.3 LTS and GitHub for version control.