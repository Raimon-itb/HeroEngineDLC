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

| ID  | Scenario                  | User Input                              | Expected Result                                      |
|-----|--------------------------|------------------------------------------|------------------------------------------------------|
| T01 | Create valid hero        | Name: Aldric, Class: 1, Level: 3         | Hero created successfully and stats displayed        |
| T02 | Invalid class input      | Class: 5                                 | Error message shown, user asked again                |
| T03 | Invalid level (text)     | Level: abc                               | Error message shown, user asked again                |
| T04 | Invalid level (<1)       | Level: 0                                 | Error message shown, user asked again                |
| T05 | Add valid abilities      | Input: 1,2,3                             | Abilities added and displayed sorted by rarity       |
| T06 | Duplicate ability        | Input: 1,1                               | Exception shown, user asked to retry                 |
| T07 | Invalid ability option   | Input: 9                                 | Error message shown, retry ability selection         |
| T08 | No abilities edge case   | Skip or fail adding abilities            | System handles safely (fallback attack)              |
| T09 | Start combat             | Press ENTER                              | Combat starts and runs without crash                 |
| T10 | Combat execution         | Normal playthrough                       | Damage applied and enemies defeated progressively    |
| T11 | Combat log generation    | Finish battle                            | battle_log.txt file created                          |
| T12 | End game message         | After combat                             | Final message displayed correctly                    |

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

## ⚠️ Error Handling

* Invalid hero level → exception
* Duplicate ability → exception
* Ability not found → exception
* Dead combatant cannot act

---

## 👨‍💻 Author

Student: Raimon Pera Garcia
Course: DAMv1
Subject: Entorns, Programació i Processos

---
