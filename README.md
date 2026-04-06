# ⚔️ HeroEngine — OOP Quest

## 📖 Project Description

HeroEngine is a C# console-based combat engine developed as part of an Object-Oriented Programming project.

The system models a fantasy world where different types of heroes (Warriors, Mages, Rogues) fight against enemies from the Bug Primordial using abilities, combat logic, and polymorphism.

The project demonstrates core and advanced OOP principles such as:

* Inheritance
* Polymorphism
* Interfaces
* Encapsulation
* SOLID principles

---

## 🧩 Features by Chapter

### 🛡️ Chapter 1 — Hero Hierarchy

* Abstract base class `Hero`
* Derived classes:

  * `Warrior`
  * `Mage`
  * `Rogue`
* Polymorphic methods:

  * `Attack()`
  * `ReceiveDamage()`
* Automatic stat scaling based on level

---

### ⚔️ Chapter 2 — Ability System

* Interface `IAbility`
* Enums:

  * `AbilityType`
  * `Rarity`
* Ability system:

  * Add abilities to heroes
  * Prevent duplicate abilities
  * Sort abilities by rarity
* Example abilities:

  * Thunder Smash
  * Iron Fortress
  * Second Wind
  * War Taunt

---

### 🧟 Chapter 3 — Combat Engine

* Interface `ICombatant` (heroes and enemies share behavior)
* Enemy hierarchy:

  * `Minion`
  * `Elite`
  * `Boss`
* Turn-based combat system:

  * Initiative-based order
  * Automatic ability selection
* Combat log saved to file (`battle_log.txt`)
* Helper class:

  * `CombatHelper` (statistics)

---

## 🧠 UML (Simplified)

```
┌───────────────────────────────┐
│         ICombatant            │
├───────────────────────────────┤
│ + Name : string              │
│ + CurrentHP : int            │
│ + IsAlive : bool             │
├───────────────────────────────┤
│ + Attack() : int             │
│ + ReceiveDamage(int)         │
│ + GetInitiative() : int      │
│ + ChooseAbility() : IAbility │
└───────────────▲───────────────┘
                │
     ┌──────────┴──────────┐
     │                     │
┌───────────────┐   ┌───────────────┐
│     Hero      │   │     Enemy     │
├───────────────┤   ├───────────────┤
│ - Name        │   │ - Name        │
│ - Level       │   │ - MaxHP       │
│ - MaxHP       │   │ - CurrentHP   │
│ - CurrentHP   │   ├───────────────┤
│ - abilities[] │   │ + Attack()    │
├───────────────┤   │ + ReceiveDamage()│
│ + AddAbility()│   │ + GetInitiative()│
│ + ShowAbilities() │└───────▲────────┘
│ + UseAbility() │           │
│ + ChooseAbility()│  ┌──────┼──────┐
└───────▲────────┘  │      │      │
        │           │      │      │
 ┌──────┼──────┐  ┌────┐ ┌────┐ ┌────┐
 │Warrior│Mage │  │Minion│Elite│Boss │
 └──────┴──────┘  └────┘ └────┘ └────┘


┌───────────────────────────────┐
│          IAbility             │
├───────────────────────────────┤
│ + Name : string              │
│ + Type : AbilityType         │
│ + Rarity : Rarity            │
│ + Cost : int                 │
├───────────────────────────────┤
│ + Execute(Hero)              │
└───────────────▲───────────────┘
                │
        ┌───────────────┐
        │  AbilityBase  │
        └──────▲────────┘
               │
 ┌─────────────┼─────────────┬─────────────┬─────────────┐
 │ThunderSmash │IronFortress │SecondWind   │WarTaunt     │
 └─────────────┴─────────────┴─────────────┴─────────────┘


┌───────────────────────────────┐
│        AbilityType (enum)     │
├───────────────────────────────┤
│ Attack                        │
│ Defense                       │
│ Healing                       │
│ Support                       │
└───────────────────────────────┘

┌───────────────────────────────┐
│         Rarity (enum)         │
├───────────────────────────────┤
│ Common                        │
│ Rare                          │
│ Epic                          │
│ Legendary                     │
└───────────────────────────────┘
```

---

## ▶️ How to Run

### Requirements

* .NET 6 or higher
* JetBrains Rider / Visual Studio

### Steps

```bash
git clone <your-repo-url>
cd HeroEngine
dotnet build
dotnet run
```

---

## 🧪 Test Cases

| ID  | Test Name           | Description                          | Input                          | Expected Output                              |
|-----|--------------------|--------------------------------------|--------------------------------|----------------------------------------------|
| T01 | Hero Creation      | Create hero with valid level         | Warrior("Aldric", 3)           | HP and stats scaled correctly                |
| T02 | Invalid Level      | Create hero with level < 1           | Hero("Test", 0)                | Exception thrown                             |
| T03 | Add Ability        | Add new ability to hero              | Add ThunderSmash               | Ability added successfully                   |
| T04 | Duplicate Ability  | Add same ability twice               | Add ThunderSmash twice         | Exception thrown                             |
| T05 | Show Abilities     | List abilities ordered by rarity     | Multiple abilities             | Sorted by rarity (DESC)                      |
| T06 | Use Ability        | Execute ability                      | "Thunder Smash"                | Activation message displayed                 |
| T07 | No Abilities       | Hero without abilities               | New hero, no abilities         | Uses basic Attack()                          |
| T08 | Combat Start       | Start battle                         | Heroes vs Enemies              | Combat runs without errors                   |
| T09 | Initiative Order   | Check turn order                     | Multiple combatants            | Ordered by initiative (DESC)                 |
| T10 | Damage Application | Apply damage                         | Attack()                       | Target HP decreases correctly                |
| T11 | Death Handling     | Kill combatant                       | HP <= 0                        | Combatant removed from combat                |
| T12 | Combat End         | End battle condition                 | All enemies defeated           | Combat ends correctly                        |
| T13 | Combat Log         | Log generation                       | Run combat                     | battle_log.txt created with actions          |
| T14 | Ability Priority   | Choose best ability automatically    | Multiple abilities             | Highest rarity ability selected              |

### ✔ Hero Creation

* Create heroes with different levels
* Verify stats scale correctly

### ✔ Ability System

* Add abilities to hero
* Prevent duplicate abilities
* Display abilities sorted by rarity

### ✔ Combat System

* Run combat between heroes and enemies
* Verify:

  * Turn order (initiative)
  * Damage application
  * Death handling
* Check generated file:

  * `battle_log.txt`

---

## 📁 Project Structure

```
HeroEngine/
│
├── Heroes/
│   ├── Hero.cs
│   ├── Warrior.cs
│   ├── Mage.cs
│   └── Rogue.cs
│
├── Abilities/
│   ├── IAbility.cs
│   ├── AbilityBase.cs
│   ├── AbilityType.cs
│   ├── Rarity.cs
│   └── Abilities...
│
├── Combat/
│   ├── ICombatant.cs
│   ├── CombatEngine.cs
│   └── CombatHelper.cs
│
├── Enemies/
│   ├── Enemy.cs
│   ├── Minion.cs
│   ├── Elite.cs
│   └── Boss.cs
│
├── Program.cs
└── battle_log.txt
```

---

## ⚠️ Error Handling

* Invalid hero level → exception
* Duplicate ability → exception
* Ability not found → exception
* Dead combatant cannot act

---

## 🧱 Design Principles

* **SOLID principles**
* **Open/Closed Principle** → new abilities without modifying system
* **Single Responsibility Principle** → helpers and separation of logic
* **Polymorphism** → no type checking with `if/switch`

---

## 🚀 Future Improvements

* Smarter AI for ability selection
* Mana system integration
* Status effects (poison, stun, etc.)
* Graphical interface

---

## 👨‍💻 Author

Student: [Your Name]
Course: DAM/DAW
Subject: Entorns, Programació i Processos

---
