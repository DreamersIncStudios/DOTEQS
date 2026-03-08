# DOT EQS

A lightweight **Environment Query System (EQS)** built in **Unity DOTS/Entities** for AI spatial decision-making.

This project generates candidate points around an agent, evaluates them with modular tests, and selects the best-scoring result for use in gameplay logic. It is designed as a practical, data-oriented foundation for behaviors such as:

- finding cover
- choosing movement destinations
- selecting tactical positions
- evaluating locations relative to a target

The project uses **Unity 6**, **Entities**, and **URP**, and supports both **ScriptableObject-driven query authoring** and **ECS buffer generation** for DOTS workflows.

---

## Features

- **Modular query generators**
  - Grid generator
  - Circle generator
  - Donut generator
  - NavMesh sample generator

- **Composable scoring tests**
  - Queries can evaluate generated points using one or more tests
  - Scores are combined to determine the best result

- **ScriptableObject-based authoring**
  - Create reusable `EnvironmentQueryAsset` assets in the editor
  - Configure generators and tests without hardcoding logic

- **DOTS/ECS integration**
  - Query points can be baked into ECS entities
  - Candidate points are stored in dynamic buffers for data-oriented processing

- **Runtime query execution**
  - Run queries continuously or on arrival depending on agent strategy
  - Use context such as querier and target transforms

- **Debug visualization**
  - Candidate points and selected results can be visualized with gizmos during play mode

---

### Key files

#### `EnvironmentQueryAsset.cs`
Defines the main query asset.  
An `EnvironmentQueryAsset` contains:

- a required **generator**
- a list of **tests**
- an **agent strategy**
- optional runtime behavior settings such as `runOnce` and `waitDuration`

This is the main asset used to define a query in the editor.

#### `EQSContext.cs`
Contains the runtime context for a query, including:

- querier transform and position
- target transform and position

The context is refreshed before execution so the query uses up-to-date spatial data.

#### `EQSQueryRunner.cs`
Handles query execution at runtime.  
It can:

- run a configured query
- store the last result
- expose the best position
- optionally execute every frame depending on strategy

#### `EQSRunResult.cs`
Represents the result of a query execution, including:

- whether the query succeeded
- the best position
- the best score
- the best index
- the full list of scored candidates

#### `QueryPoint.cs`
Represents a generated candidate point, including data such as:

- world position
- normal
- validity
- score

There is also a buffer-friendly ECS version used for DOTS processing.

#### `Generators/`
Contains the point generation logic.

- **GridGenerator**: creates evenly spaced points in a square area
- **CircleGenerator**: distributes points in a circular area
- **DonutGenerator**: creates ring-based point distributions
- **NavMeshSampleGenerator**: samples valid points from the NavMesh around the querier

#### `Tests/`
Contains scoring logic used to evaluate candidate points.

- **DistanceToTargetTest**: scores points based on distance to the target, with support for preferring near or far points

#### `Authoring/EQSBaker.cs`
Bakes authoring data into ECS entities.  
When a query asset is assigned, the baker adds the appropriate generator component and point buffer to the entity.

#### `Systems/EQSUpdateSystem.cs`
Runs ECS jobs that generate query points into buffers for entities using the configured generator component.

---

## How It Works

The EQS pipeline follows three main stages:

### 1. Generate candidate points

A query begins by using a configured generator to produce a set of candidate positions around the querier.

Examples:

- **Grid** generates points in a rectangular area
- **Circle** generates points in a radial layout
- **Donut** generates points between an inner and outer radius
- **NavMesh Sample** generates points constrained to valid NavMesh positions

These positions become the candidate set for evaluation.

---

### 2. Evaluate each candidate

Each generated point is scored by the tests assigned to the query.

For every candidate:

1. Start with a score of `1`
2. Run each test in sequence
3. Multiply the current score by the test result
4. If the score reaches `0` or below, stop evaluating that point

This means tests act as weighted filters:

- strong matches keep a high score
- poor matches reduce the score
- invalid or undesirable points can effectively be rejected

The current implementation includes a **distance-to-target** test, but the system is structured so more tests can be added easily.

---

### 3. Select the best result

After all candidates are evaluated, the query returns:

- the **best-scoring point**
- the **best score**
- the **index of the best candidate**
- the **full candidate list** for debugging or visualization

If no valid candidates are found, the query returns a failure result.

---

## Runtime Flow

At runtime, the typical flow looks like this:

1. Create an `EnvironmentQueryAsset`
2. Assign a generator and one or more tests
3. Provide a querier and optionally a target
4. Execute the query
5. Use the best result for movement, targeting, or AI decision-making

In the current project, this can happen through:

- **ScriptableObject-driven execution** using the query asset directly
- **ECS-based generation** using baked entities and dynamic buffers

---


## Notes

- The project is structured as a foundation for further expansion
- Additional tests can be added to support more advanced tactical reasoning
- ECS generation currently focuses on producing candidate buffers for DOTS workflows


---

## Tech Stack

- **Unity Entities (DOTS)**
---

## Goal of the Project

The goal of this project is to provide a simple, extensible EQS-style framework in Unity using a data-oriented approach. It is intended as both a prototype and a learning-friendly starting point for building more advanced AI spatial reasoning systems.

---

## Future Expansion Ideas

Potential next steps for the project include:
- Gizmo drawing helps inspect generated and selected points during play mode
- more scoring tests
- weighted normalization strategies
- obstacle and line-of-sight evaluation
- cover analysis
- threat-aware scoring
- visualization tools in custom inspectors
- ECS-native scoring and result selection
- agent movement integration

---
