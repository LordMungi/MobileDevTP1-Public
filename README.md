# Camiones
## PATRONES DE DISEÑO APLICADOS
### 1. SINGLETON
* Dónde: `GameManager.cs` y `SceneLoader.cs`.
* Uso: Garantiza una única instancia global para controlar el flujo de la partida y la carga asíncrona de escenas desde cualquier script sin acoplar referencias.

### 2. OBJECT POOLING
* Dónde: `ConcurrentPool.cs`, `IResettable.cs`, `BolsaManager.cs` y `Bolsa.cs`.
* Uso: Reutiliza un conjunto pre-instanciado de bolsas de dinero mediante `Assign()` y `Reset()`, evitando crear y destruir objetos en tiempo de ejecución y reduciendo la basura en memoria (GC).

### 3. OBSERVER
* Dónde: `Player.cs`, `GameManager.cs`, `ControladorDeDescarga.cs`, `PlayerHUD.cs` y `GameHUD.cs`.
* Uso: Desacopla la lógica del juego de la UI usando eventos (`Action`) como `OnMoneyChanged`, `OnBagsChanged` y `OnTimeChanged`, actualizando el Canvas solo cuando ocurren cambios.
