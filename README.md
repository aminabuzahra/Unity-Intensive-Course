# Unity Intensive Course

C# scripts from a Unity course I taught between October 2024 and April 2025. The lectures go from the basics of object-oriented C# to a physics-based character controller, audio and UI.

The repository holds the scripts only, without scenes or project settings. Some comments are in Arabic.

## Lectures

Numbers with no folder are lectures that have no code here.

### Object-oriented C#

| Lecture | Topics |
| --- | --- |
| [7](Assets/Scripts/Lectures/Lecture%207) | Loops, nested conditions, first classes |
| [8](Assets/Scripts/Lectures/Lecture%208) | Encapsulation, static members |
| [9](Assets/Scripts/Lectures/Lecture%209) | Getters and setters, inheritance |
| [10](Assets/Scripts/Lectures/Lecture%2010) | Method overriding, structs |
| [11](Assets/Scripts/Lectures/Lecture%2011) | Generics, lists, operator overloading |

### Unity basics

| Lecture | Topics |
| --- | --- |
| [12](Assets/Scripts/Lectures/Lecture%2012) | MonoBehaviour and keyboard input |
| [13](Assets/Scripts/Lectures/Lecture%2013) | Input and the Transform component |
| [14](Assets/Scripts/Lectures/Lecture%2014) | Moving, rotating and scaling an object |
| [15](Assets/Scripts/Lectures/Lecture%2015) | Enums, dragging an object with the mouse |
| [16](Assets/Scripts/Lectures/Lecture%2016) | Camera follow, colors, movement |
| [17](Assets/Scripts/Lectures/Lecture%2017) | Smoother camera follow with Slerp |

### Deeper C#

| Lecture | Topics |
| --- | --- |
| [18](Assets/Scripts/Lectures/Lecture%2018) | Interfaces, structs |
| [19](Assets/Scripts/Lectures/Lecture%2019) | Interfaces in practice, delegates, references |
| [20](Assets/Scripts/Lectures/Lecture%2020) | Static classes, DateTime, review |
| [21](Assets/Scripts/Lectures/Lecture%2021) | Casting, exceptions, the object type |
| [22](Assets/Scripts/Lectures/Lecture%2022) | Delegates, events, sorting lists |
| [23](Assets/Scripts/Lectures/Lecture%2023) | Action, UnityEvent, lambdas, recursion |
| [24](Assets/Scripts/Lectures/Lecture%2024) | Abstract classes, boxing and upcasting, method chaining |
| [25](Assets/Scripts/Lectures/Lecture%2025) | List extensions, sorting, the new keyword |
| [26](Assets/Scripts/Lectures/Lecture%2026) | Custom lists, yield return |

### Movement, physics and more C#

| Lecture | Topics |
| --- | --- |
| [27](Assets/Scripts/Lectures/Lecture%2027) | Coroutines |
| [28](Assets/Scripts/Lectures/Lecture%2028) | Coroutines and child objects: a kinetic sculpture |
| [29](Assets/Scripts/Lectures/Lecture%2029) | First Rigidbody controller |
| [30](Assets/Scripts/Lectures/Lecture%2030) | Bitwise operations and masks |
| [31](Assets/Scripts/Lectures/Lecture%2031) | Camera movement, enum flags, tuples, Unity attributes |
| [32](Assets/Scripts/Lectures/Lecture%2032) | Constants and readonly, dictionaries, hash codes |
| [33](Assets/Scripts/Lectures/Lecture%2033) | Physics: raycasts, overlap spheres, ignoring collisions |
| [34](Assets/Scripts/Lectures/Lecture%2034) | Final Rigidbody character controller |
| [36](Assets/Scripts/Lectures/Lecture%2036) | Nullable types, string and StringBuilder |

### Audio, scenes and UI

| Lecture | Topics |
| --- | --- |
| [38](Assets/Scripts/Lectures/Lecture%2038) | Audio sources and sound effects |
| [45](Assets/Scripts/Lectures/Lecture%2045) | Spawning, collisions, triggers, moving between scenes |
| [50](Assets/Scripts/Lectures/Lecture%2050) | UI: text, images and RectTransform |

The [Discussions](Assets/Scripts/Discussions) folder has extra examples written to answer questions that came up during the course.

## How to use the scripts

1. Open or create a Unity project. The course used Unity 2022.3.
2. Copy a lecture folder into your project's `Assets` folder.
3. Attach a script that inherits from `MonoBehaviour` to a GameObject, then press Play.

Some scripts expect certain components or objects in the scene, such as a Rigidbody or an AudioSource. The scripts read input through the `Input` class, so in newer Unity versions set **Active Input Handling** to **Both** in the Player settings.

## Related

- [C-Sharp-Course](https://github.com/aminabuzahra/C-Sharp-Course): C# fundamentals inside Unity
- [Thinking_In_Python](https://github.com/aminabuzahra/Thinking_In_Python): Python for beginners and beyond

By [Amin Abu-Zahra](https://github.com/aminabuzahra)
