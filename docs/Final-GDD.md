# Game Design Document

>**Game Design Document Outline**

*A game design document is a blueprint from which a game is to be built.  As such, every single detail necessary to build the game should be addressed.  The larger the team and the longer the design and development cycle, the more critical is the need.  For your purpose, the intent is to capture as much as possible of your design.  I want you to think big…bigger than what you are able to develop.  I also want you to be clear about what the software delivers and what the design entails.  My recommendation is that you define the ultimate game and then clarify what it is that you have developed.  If you are finding it too difficult to do that, you may produce too documents.*

## Overview

### Game Concept
> The game was conceptualized from the idea of combining the game keep away with the inverse of Monopoly, drawing inspirations from other various party games. The idea was "What if instead of buying some property, you had to be the first to reach it? And if you don't reach it first, you have to steal it from the one that does have it. A game of keeping your found property away from all the other players!

### Genre
> The game is a board game, one that is meant to be played by 4 people at a time. It draws from its party game inspirations, and therefore is also meant to be a fun party game as well.

### Target Audience
> Casual board game lovers, as well as those who enjoy a bit of strategizing. Players who enjoy a game that can last for a while, and enjoy messing with their friends. 

### Game Flow Summary
How does the player move through the game.   Both through framing interface and the game itself.
> Players roll the dice to move on the board and reach the object of interest, an artifact, first. Hold it by the end of each turn to earn points. If you don't have it, take it from the player that does by passing them. Repeat until you have gained the amount of points needed to win.

### Look and Feel
What is the basic look and feel of the game?  What is the visual style?
> The digital prototype is low-poly, simple controls by pressing buttons in order to roll the dice and make a decision. The camera is static, top-down, in view of the whole board in order to see all actions made.

## Gameplay and Mechanics
### Gameplay
> Standard gameplay for your typical board game. Click a button to roll the dice, the player piece moves that many spaces. Players have the option to spend items, if they have any, in order to benefit themselves or hinder the other players.

#### Game progression
> A player must be in possession of the artifact in order to score a point when the turn ends. A turn ends when all players have moved. Items can assist in this regard. The more points a player has, the closer they are to winning. The more items a player has, the more chances they have of sabotaging other players or benefiting themselves.

#### Mission/challenge Structure
> The mission of each player is to gain the required amount of points in order to win the game before the other players do. However, the other players will have the opportunity to sabotage your efforts through various methods during the game. Conversely, there will be moments during the game where you will be able to do the same to them. The challenge will be to find a balance between keeping the ability to score points while preventing the other players from sabotaging you in turn. 

#### Puzzle Structure
> The board is shaped like a cross, with a total of 28 spaces that form a looping path for the players to traverse. Some spaces are normal and have no effect on the player. Some spaces are special in that they cause events to happen. These events either benefit or hinder the one that lands on them, or have the effect occur for every other player instead. They may also grant an item to the player that lands on them. 

#### Objectives
What are the objectives of the game?
> The main objective of the player is to win the game. A player can only win the game if they accrue the required amount of points. These points can only be earned by holding the artifact by the end of a turn. Alternatively, points can be earned through alternative means, of which can be achieved through special spaces or items. 

#### Play Flow
How does the game flow for the game player?
> The flow of play is simple, yet thought-provoking (if only slightly). The concept is simple: get the artifact and hold it for as long as you can. But there is challenge there. You have to think about how far the other players are from you, since just passing you is what's required to take the artifact. Is there move before or after you? Are they close to a teleport space near you? Do they have the item that can steal it from you even if they are far away? The different spaces, items, and turn order have an impact on your thought process while playing the game. 

### Mechanics
What are the rules to the game, both implicit and explicit.  This is the model of the universe that the game works under.  Think of it as a simulation of a world, how do all the pieces interact?  This actually can be a very large section.
> There are 4 players in total, all of which have the same set of rules. They can only move when it is their turn, and when it is they move using a dice roll. The dice rolls from 1-6 inclusive, and when all players have moved a turn ends. The player holding the artifact by the end of the turn earns a point. If a player earns three points consecutively then they drop the artifact to allow other players to earn points as well. Each player has an inventory of 2 slots total. If they land on an item space with a full inventory, they are given the chance to either replace one of their existing items or decline it. All players must adhere to the rules imposed by special spaces, whether they are land-on only or pass-through spaces. The player who reaches the required amount of points first wins. 

#### Physics
How does the physical universe work?
> Physics in the game is simplistic. Players are static, and only move when they roll the dice, and only move up, down, left, or right depending on where they are on the board. The artifact hovers over a space, then over a player when it is picked up, then dropped back down to hover over a space if it is dropped. The same goes for two of the available items: coins and false artifacts. If either are placed onto a board space, then they hover over that space and disappear if they are passed over by a player.

#### Movement
> A player's movement is controlled by a dice roll. Once a player rolls a dice, then they move clockwise along the board that many spaces. If they land on a teleport space, then they immediately jump to the specified area. If they run into a coin trap space (laid out by another player), then they move backwards instead. If they run into a false artifact space, then they are held still unable to move in their next turn. 

#### Objects
How to pick them up and move them?
> There are 3 types of items that can be acquired during play: a coin, a lasso, and a false artifact. Only 2 of the 3 can be placed down, the coin and the false artifact. When it is a player's turn, they have the opportunity to use their items before they roll. If they decide to use a false artifact or a coin, then it is placed on the space they are currently on before they move. The objects disappear when they are passed over by another player. 

#### Actions
including whatever switches and buttons, are used, interacting with objects, and what means of communication are used.
> The main action of the player is to roll the dice, so that their player piece can move along the board. Another action they have is to use their items. Items can only be used at the beginning of their turn. They can also agree or disagree to replacing an item in their inventory if it is full and they pass an item space. They also have the ability to do the same if they pass over a teleport space and it prompts them if they want to teleport or not. 

#### Combat
If there is combat or even conflict, how is this specifically modeled?
> Confrontation and conflict between players is handled in 2 different ways: stealing the artifact from a player, or using an item. Stealing the artifact happens passively when a player passes by the one holding it. Items can be used at the beginning of a player's turn only, and offer three choices. Using a lasso steals the artifact from the player who's holding it from anywhere on the board regardless of position. Coins can either be used to gain a point even without the artifact or as a trap, which sends the player who lands on or passes it in the opposite direction. False artifacts, when picked up any player, will skip that player's move in the next turn. 

#### Economy
What is the economy of the game? How does it work?
> Economy comes in the form of 2 things: points gained and items. Points are gained passively at the end of ever turn to the player who is holding the artifact. If a player moves and steals the artifact from the one holding it before the turn ends, then they are awarded the point instead. Items on the other hand are granted when a player passes by or lands on an item space, and grants one of the three items. If they have a full inventory already, then they are granted the option of whether or not they want to replace an item they have. In terms of points, players can use coins to either place a trap or gain a point, so items connect to gaining points as well. 

#### Screen Flow
A graphical description of how each screen is related to every other and a description of the purpose of each screen.
> The game itself consists of 4 core elements: the board itself, each player menu, the event log, and the roll dice button. A player's menu will update as the game goes on, displaying items in their inventory, point total, and whether or not it is their turn. This can also be tracked by looking at the event log, which records all the actions taken during every turn. 

### Game Options
What are the options and how do they affect gameplay and mechanics?
> The first option presents itself when starting the game, which is how many points the players would like to be the goal in order to win the game. More options come later while playing the game. Players will have the option before they move to either use an item or roll the dice. More options present themselves depending on if you use the Coin item. Using a coin item either allows you to gain a point or place a trap on the space before you move. Landing on an item space with a full inventory gives you the option to either replace an item you currently have or decline and move on. Teleportation spaces offer you to teleport to the specified location or continue on the established path of the board.

Replaying and Saving.
### Replay and Savings
> The game will have a pause and restart button at the top if play would like to be halted for any reason. The restart button will be if a player or players will want to restart the game from the beginning. Ideally, it will bring the player back to the title page, ask them again how many points the players would like for the win requirement, and the game will start again.

### Cheats and Easter Eggs
> Ideally there'd be no way to cheat in the game, just have the game be mildly inconveniencing. Since the game is already fairly simple, there is no reason for there to be any kind of cheat in order to advance the game. As for Easter Eggs, I may try to include an easter egg or two about its inspirations, like Mario Party or Monopoly. Or the theming as an easter egg, like Lara Croft or Indiana Jones.

## The Story, Setting, and Character

### Story and Narrative
Includes back story, plot elements, game progression, and cut scenes.  Cut scenes descriptions include the actors, the setting, and the storyboard or script.
> The game itself has no cutscenes or overarching plot, though it does have a setting. All the players are treasure hunters, searching an ancient temple (the board itself) and looking for a n artifact. They are all competing with each other to see who can escape the temple with the artifact. Each turn ending with a player in possession of the artifact is them growing closer to escaping the temple. 

### Game World
> The game world is comprised of a temple-themed board, with the object of interest being an artifact that players will have to race to and hold in order to win. The board is in a cross shape, with normal spaces and special spaces that offer items and other effects. Some spaces detract a point from you while others instead move you forward a number of spaces. Those spaces in particular only trigger if you land on them, not just pass them. In contrast, item and teleportation spaces both activate if you either pass or land on them. If a player passes by the player holding the artifact, then the player holding the artifact must give up the artifact to them. 

#### General look and feel of the World
> The board and spaces will blend in with each other, though the spaces will maintain a darker shade as to be separately visible from the board itself for clarity's sake. The same will go for the special spaces to be implemented. They will share the same temple design, but with different shading to signify their special space identity. Their brighter shades will offer emphasis on them, which will signify to the player that each have a separate effect.

#### Areas
Including the general description and physical characteristics as well as how it relates to the rest of the world (what levels use it, how it connects to other areas).
> The entire game is contained in one area, that being the board that the game is played on. There are no other places the game takes place in, though there are spaces on the board that cause special effects to occur, as was outlined in previous sections.

### Characters
Each character should include the back story, personality, appearance, animations, abilities, relevance to the story and relationship to other characters.
> Each player in the game is functionally the same, the only differences being their color and the turn in which they move. All have the same back story as well: they are all treasure hunters traversing the ancient temple board in order to reach the artifact first and escape with it, while avoiding each other. In terms of what each player can do, also functionally the same. They can roll the dice and move, as well as use the items in their inventory. 

## Levels
### Playing Levels
Each level should include a synopsis, the required introductory material (and how it is provided), the objectives, and the details of what happens in the level.  Depending on the game, this may include the physical description of the map, the critical path that the player needs to take, and what encounters are important or incidental.
> As a board game, it doesn't have any other levels besides the working board. As stated previously, it is in the shape of a cross with spaces along the edges of it. Some spaces have no effect, while others provide either benefits or hinderances. Players move clockwise along the path of the board, and move counterclockwise if moving over a specific item trap. 

### Training level
> The game doesn't have a training level, and instructions are provided outside the game. Otherwise, if a player wanted to they can learn how to play on their own as the game is simple at its core. 

## Interface

### Visual System
If you have a HUD, what is on it?  What menus are you displaying? What is the camera model?
> There are 3 elements to the HUD/UI of the game: the player menus, the event log, and the roll dice button. The roll dice button is self explanatory. The event log records all actions taken during the session. This includes what number a player rolls, when they score/lose a point, when they pick up, use, or replace an item, when they teleport, or when move forward a number of steps. Each player has their own menu, located at each corner of the screen. When it is a player's turn, it lights up the same color as the player. 

### Control System
How does the game player control the game?   What are the specific commands?
> All commands in the game are handled by button presses. A player will press the dice roll button, which then moves the player forward that many times. If a player passes by a teleport space, they either choose "yes" or "no" if they want to teleport. If they want to use an item, they press the button on their player menu to use it. If they want to replace an item in their inventory, they have the option to choose which item or decline it. 

### Audio, Music, Sound Effects
> Typically board games don't require any music or sounds. Any sounds that are included are usually very tactile: cards being flipped, dice being rolled, maybe a victory jingle for when a player wins the game. 

### Help System
> The game itself is simple enough that players can learn how to play without any assistance. Otherwise, I would like to include a small icon somewhere on the screen that offers the player some guidance on what each special space or item can do. 

## Artificial Intelligence

### Opponent and Enemy AI
The active opponent that plays against the game player and therefore requires strategic decision making.
> The game is meant to be played by 4 players, so there is no need for an AI enemy in it. If a would want to play on their own, they can act as the other players as well. However, I may want to implement an AI to act as other players so a player can play on their own.

### Non-combat and Friendly Characters
> All other players are your opponents in the game, so there are no friendly characters (unless two players decide to work together in order for one of them to win the game). As such, is no chance for a non-combat or non-confrontation moment during the game. 

### Support AI
Player and Collision Detection, Path-finding.
> Each player is programmed to follow the path of the board, so there is no need for path finding. The same for collision detection, since there are no obstructions on the board spaces. 

## Technical

### Target Hardware
> The game is developed to be a web-based game, so it should be played only on a web browser. 

### Development Hardware and Software (including game engine)
> The game is developed on the Unity Engine in a 3D environment, using VS Code to edit code. It was developed on my laptop. 

### Network requirements
> As a game that is to be played on a web browser (a link in Unity Play), it requires internet connection to play. 

## Game Art
Key assets, how they are being developed.  Intended style.
> The game was developed using only available assets in the 3D Unity Engine. 

Source: [cs.unc.edu](http://wwwx.cs.unc.edu/Courses/comp585-s11/585GameDesignDocumentTemplate.docx)
Session Recording: https://youtu.be/eOcKPJXbcI8
