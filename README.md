# ✈️ Paper Plane Endless Flyer - Unity Prototype

¡Bienvenido/a al repositorio de **Paper Plane Endless Flyer**! Este proyecto es un prototipo jugable desarrollado en Unity enfocado en el género *Hypercasual / Idle Arcade*. El núcleo del juego consiste en lanzar un avión de papel, controlar su dirección y gestionar mejoras de estadísticas para alcanzar distancias cada vez mayores en un desierto infinito.

El objetivo principal de este desarrollo ha sido lograr un **game feel pulido, un rendimiento óptimo en móviles y un sistema de físicas blindado contra bugs de alta velocidad**.

---

## 🚀 Características Principales

### 🛸 1. Sistema de Vuelo Libre y Balístico
* **Parábola Orgánica:** El avión utiliza un sistema de movimiento artificial híbrido con físicas de Unity. Al ser lanzado, describe una parábola majestuosa en el cielo sin límites artificiales de altura.
* **Comportamiento Estético:** La malla del avión reacciona visualmente inclinándose y cabeceando de forma dinámica según su vector de velocidad vertical real (`Rigidbody.velocity.y`).

### ⚙️ 2. Economía y Sistema de Stats (Progresión Idle)
El bucle principal del juego se apoya en tres estadísticas clave que el jugador puede mejorar usando las monedas que recoge en cada vuelo:
* **Potencia (Power & Durability):** No solo escala la fuerza del impulso inicial; también gestiona la **durabilidad de la inercia**. Utiliza una curva de escalado (`nivel * 0.5s`) de modo que a nivel 60, el avión retiene su velocidad máxima de misil durante 30 segundos antes de sufrir rozamiento.
* **Planeo (Glide):** Reduce progresivamente la gravedad base y la fricción del viento, permitiendo que el avión conserve la energía horizontal durante muchísimos más metros.
* **Ganancias Offline:** Sistema de persistencia nativo con `PlayerPrefs` que calcula el tiempo real transcurrido fuera del juego (`DateTime`). Al regresar, otorga una recompensa pasiva proporcional al nivel de la stat.

### 📐 3. Generador de Terreno Cónico (Optimización Frustum)
Para garantizar un rendimiento excelente en dispositivos móviles, se implementó un generador infinito procedural inteligente:
* **Detección Vectorial:** Mediante el uso de productos escalares (`Vector3.Dot`), el script detecta hacia dónde mira el avión en tiempo real.
* **Culling Dinámico:** Genera los bloques de terreno en un cono de visión delantero y un radio de seguridad lateral. Si el jugador realiza un **giro cerrado de 180º**, el mapa destruye instantáneamente los bloques que quedan a la espalda (zona rosa) y genera los del nuevo frente, manteniéndose oculto tras la niebla del horizonte.

### 🌵 4. Mecánicas de Juego y Robustez (Anti-Bugs)
* **Géiseres con Fatiga:** Los flujos de viento impulsan al avión hacia el cielo, pero aplican una penalización de gravedad acumulativa (**x1.2 por impacto**) para evitar vuelos infinitos y forzar un fin de partida estratégico.
* **Detección Continua (CCD):** Configuración de colisión continua para evitar el "efecto túnel", garantizando que el avión choque de forma implacable contra dunas, piedras o árboles incluso a velocidades supersónicas.
* **Frenado Estricto:** Al colisionar, el `Rigidbody` activa restricciones absolutas (`FreezeAll`) y se bloquean los disparadores de los géiseres para evitar rebotes o comportamientos extraños post-mortem.

### 🏆 5. Sistema de Niveles y Dopamina
* **Hitos de Distancia:** Cuenta con una barra de progreso de nivel de personaje basada en el récord histórico (`HighScore`).
* **Súper Bonus de Nivel:** Al subir de nivel en un vuelo, la interfaz de recogida muta automáticamente para otorgar un botín masivo y gratificante equivalente a `2 * HighScore`.

---

## 🛠️ Detalles Técnicos

* **Motor:** Unity 2022.3 LTS (u otra versión que utilices)
* **Lenguaje:** C#
* **Arquitectura:** Máquina de estados básica (`GameState.Idle`, `GameState.Flying`, `GameState.Landed`) para la gestión limpia de la interfaz y del flujo de juego.
* **Persistencia:** Almacenamiento local mediante `PlayerPrefs`.

---

## 📁 Estructura del Repositorio

Para mantener el proyecto ligero y optimizado, se han excluido las carpetas temporales (`Library/`, `Temp/`, etc.). El repositorio contiene estrictamente el núcleo del desarrollo:
* `/Assets`: Todos los scripts de control (`PlaneController`, `WorldGenerator`, `UIManager`, `CameraController`), materiales, escenas y prefabs.
* `/ProjectSettings`: Configuración global del motor (capas, tags, físicas).
* `/Packages`: Registro de paquetes de dependencias.

---

## 🕹️ Instrucciones de Apertura

1. Clona este repositorio o descarga el archivo ZIP.
2. Abre **Unity Hub** y selecciona *Add -> Add project from disk*.
3. Selecciona la carpeta raíz del proyecto.
4. Abre la escena principal ubicada en `Assets/_Project/Scenes/MainScene.unity` y pulsa **Play**.
