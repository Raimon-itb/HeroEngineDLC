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
                ICombatant
                     ▲
         ┌───────────┴───────────┐
         │                       │
       Hero                   Enemy
         ▲                       ▲
 ┌───────┼───────┐       ┌───────┼───────┐
 │       │       │       │       │       │
Warrior Mage   Rogue   Minion  Elite   Boss

Hero
 ├── List<IAbility>
 ├── AddAbility()
 ├── ChooseAbility()

IAbility
 ├── Name
 ├── Type
 ├── Rarity
 ├── Execute()

AbilityBase
 ├── ThunderSmash
 ├── IronFortress
 ├── SecondWind
 ├── WarTaunt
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
