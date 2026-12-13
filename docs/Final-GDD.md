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

#### Economy

What is the economy of the game? How does it work?

#### Screen Flow

A graphical description of how each screen is related to every other and a description of the purpose of each screen.

### Game Options

What are the options and how do they affect gameplay and mechanics?

Replaying and Saving.

### Replay and Savings

### Cheats and Easter Eggs

## The Story, Setting, and Character

### Story and Narrative

Includes back story, plot elements, game progression, and cut scenes.  Cut scenes descriptions include the actors, the setting, and the storyboard or script.

### Game World

#### General look and feel of the World

#### Areas

including the general description and physical characteristics as well as how it relates to the rest of the world (what levels use it, how it connects to other areas).

### Characters

Each character should include the back story, personality, appearance, animations, abilities, relevance to the story and relationship to other characters.

## Levels

### Playing Levels

Each level should include a synopsis, the required introductory material (and how it is provided), the objectives, and the details of what happens in the level.  Depending on the game, this may include the physical description of the map, the critical path that the player needs to take, and what encounters are important or incidental.

### Training level

## Interface

### Visual System

If you have a HUD, what is on it?  What menus are you displaying? What is the camera model?

### Control System

How does the game player control the game?   What are the specific commands?

### Audio, Music, Sound Effects

### Help System

## Artificial Intelligence

### Opponent and Enemy AI

The active opponent that plays against the game player and therefore requires strategic decision making.

### Non-combat and Friendly Characters

### Support AI

Player and Collision Detection, Path-finding.

## Technical

### Target Hardware

### Development Hardware and Software (including game engine)

### Network requirements

## Game Art

Key assets, how they are being developed.  Intended style.

Source: [cs.unc.edu](http://wwwx.cs.unc.edu/Courses/comp585-s11/585GameDesignDocumentTemplate.docx)
