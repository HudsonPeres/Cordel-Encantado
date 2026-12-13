# README — O Cordel Encantado de João Barros
_______________________
**Universidade da Beira Interior**


**Mestrado em Design e Desenvolvimento de Jogos Digitais**

**Hudson Alexandre Araújo Peres**
________________________

**Projeto:** Jogo de Plataforma 2D (Action Platformer) com Boss Fight  
**Estética:** Xilogravura / Cordel Nordestino (Preto e Branco, Alta Definição)  
**Motor:** Unity 2D (Core / URP)  
**Versão do Projeto:** Alpha  
**Plataformas Alvo:** Windows, macOS, Ubuntu (Linux)  
**Documentação de Referência:** [Unity 2D Docs](https://docs.unity.com/en-us)

---

## Visão Geral do Jogo

**O Cordel Encantado de João Barros** é um jogo de plataforma 2D de ação com estética inspirada na xilogravura e na literatura de cordel do sertão nordestino. O jogador controla **João Barros**, um herói cangaceiro que precisa de resgatar a sua amada **Maria Salete** das garras do vilão **Tonho Tinhoso**.

O jogo combina exploração de plataformas, combate corpo a corpo e à distância, coleta de itens e uma batalha de chefe em duas fases (humano e lobisomem).

---

## Funcionalidades Implementadas (Features)

### Movimentação e Combate (João Barros)
- Correr, andar e alternar entre os dois modos (velocidades diferentes).
- Pulo com física ajustada (Rigidbody2D e CapsuleCollider2D).
- Combate com facão: ataques contextuais (parado, andando, correndo, pulando).
- Sistema de dano: knockback, invencibilidade temporária (piscar) e perda de corações.
- Morte e respawn: tela escura (fade out) e recarregamento da cena.

### Sistema de Vida e Itens
- **Corações de Vida:** 5 corações, com drop aleatório de inimigos derrotados.
- **Itens de Coleta:** Água, Comida e Sela (necessários para avançar com o Teobaldo).
- **HUD:** Corações no canto superior esquerdo e ícones dos itens coletados por baixo.
- **Checkpoints implícitos:** Ao morrer, o jogador recomeça a fase, mas mantém os itens já coletados (via `GameManager` persistente).

### Inimigos
- **Cangaceiro Melee:** Patrulha, ataca com facão, sofre knockback e tem invencibilidade.
- **Cangaceiro Ranged:** Patrulha, dispara projéteis e morre com um golpe.
- **Sistema de Respawn:** Inimigos reaparecem após 1 minuto, apenas quando estão fora da câmara.

### Fases
- **Fase 1-1 (O Sertão):** Plataformas, coleta de itens, diálogo com o Teobaldo e transição.
- **Fase 1-2 (A Cavalgada):** Corrida automática (*Endless Runner*) com o Teobaldo, obstáculos e transição dia/noite (removida, substituída por background).
- **Fase 1-3 (O Confronto):** Arena de chefe com Tonho Tinhoso (duas fases: humano e lobisomem), plataformas com `Platform Effector 2D` e diálogos em cordel.

### Interface (UI)
- Menu Principal com navegação por teclado/comando e botões que aumentam ao serem selecionados.
- Tela de Introdução com texto introdutório.
- Caixas de diálogo estilo RPG (Teobaldo e Tonho Tinhoso) com indicador "[T] Continuar".
- Menu de Pausa funcional em todas as fases (P ou botão Menu do Xbox), com opções "Continuar" e "Voltar ao Menu".
- Tela final de agradecimento com retorno ao menu (qualquer tecla).

### Áudio
- Música de fundo distinta para Menu/Intro, Fase 1-1 e Chefe.
- Efeitos sonoros: espadada do herói, espadada do inimigo, tiro, dano, morte, pulo, coleta de itens, galope e relincho do Teobaldo.
- Sistema de áudio persistente (`AudioManager`) que sobrevive às mudanças de cena.

---

## Estrutura de Pastas

```
Assets/
├── Art/
│   ├── Characters/ (Player, Inimigos, Chefe)
│   ├── Environment/ (Tiles, Fundos, Objetos)
│   └── UI/ (Ícones, HUD, Menus)
├── Animations/ (Clips e Controllers)
├── Audio/ (Músicas e SFX)
├── Prefabs/ (Personagem, Inimigos, Itens, PauseManager)
├── Scenes/ (MainMenu, Intro, Fase_1_1, Fase_1_2_Corrida, Fase_1_3, EndScreen)
├── Scripts/ (Movimento, Combate, IA, Managers)
└── Sprites/ (Atlas e Sheets)
```

---

## Scripts Principais

| Script | Responsabilidade |
| :--- | :--- |
| `PlayerController.cs` | Movimento, combate, dano, vida e animações do João. |
| `BossController.cs` | IA do chefe, ataques, transformação, diálogos e morte. |
| `EnemyPatrol.cs` | IA de patrulha e ataque do Cangaceiro Melee. |
| `EnemyRanged.cs` | IA de patrulha e tiro do Cangaceiro Ranged. |
| `EnemyHealth.cs` | Sistema de vida, dano, respawn e drop de corações. |
| `Projectile.cs` | Movimento e dano dos projéteis. |
| `GameManager.cs` | Persistência de itens e UI entre cenas. |
| `AudioManager.cs` | Gestão global de música e efeitos sonoros. |
| `PauseMenu.cs` | Sistema de pausa e navegação nos menus. |
| `TeobaldoController.cs` | Diálogo do Teobaldo e transição de fase. |
| `RunnerManager.cs` | Controle da corrida automática e velocidade do Teobaldo. |
| `TeobaldoJump.cs` | Pulo do Teobaldo (com som e controle de galope). |
| `WaterArea.cs` / `ItemCollectible.cs` | Coleta de água e itens. |
| `HealthPickup.cs` | Cura ao apanhar corações. |

---

## Configurações Técnicas

### Importação de Sprites
| Configuração | Valor |
| :--- | :--- |
| **Texture Type** | Sprite (2D and UI) |
| **Pixels Per Unit (PPU)** | 100 (consistente em todo o projeto) |
| **Filter Mode** | Bilinear |
| **Compression** | Normal Quality |
| **Generate Mip Maps** | Desabilitado |
| **Pivot** | Bottom Center (personagens) |

### Física 2D
- **Rigidbody2D:** Dynamic, Gravity Scale 3, Freeze Rotation Z.
- **Colliders:** Box/Capsule, com Physics Material 2D (Friction 0, Bounciness 0).
- **Ground Check:** Objeto vazio nos pés com CircleCollider2D e Layer "Ground".
- **Tilemap:** `Tilemap Collider 2D` + `Composite Collider 2D` (usado por composite) para otimização.

### Animação
- **Animator Controllers:** Separados para Player, Inimigos e Chefe.
- **Sample Rate:** 12 FPS (estética de cordel).
- **Transições:** `Has Exit Time` desativado para ações responsivas (ataques e pulo).

---

## Controles

### Teclado
| Ação | Tecla |
| :--- | :--- |
| Mover | A / D ou Setas |
| Pular | Espaço |
| Atacar | T |
| Alternar Corrida | Shift Esquerdo |
| Pausar | P |
| Interagir / Avançar Diálogo | T |
| Voltar ao Menu (Tela Final) | Qualquer tecla |

### Comando Xbox
| Ação | Botão |
| :--- | :--- |
| Mover | Analógico Esquerdo / D-Pad |
| Pular | A (JoystickButton0) |
| Atacar / Interagir | X (JoystickButton2) |
| Alternar Corrida | Y (JoystickButton3) |
| Pausar | Menu (JoystickButton7) |

---

## Como Jogar (Build)

1. Descarregue a pasta do build correspondente ao seu sistema operativo:
   - `Builds/Windows` (ficheiro `.exe` + pasta `_Data`)
   - `Builds/macOS` (ficheiro `.app`)
   - `Builds/Linux` (executável + pasta `_Data`)
2. Execute o ficheiro principal.
3. **Não separe** o executável da pasta `_Data`.

ou 

pode jogar online por: 

https://play.unity.com/en/games/ad0f88c4-a55e-4b30-9ec7-85901bcd5bfd/cordel-encantado

---

## Ferramentas Utilizadas

- **Unity 6 (6000.6.7f1)** com URP 2D.https://github.com/HudsonPeres/Cordel-Encantado
- **Cinemachine** (câmara virtual e confiner 2D).
- **TextMeshPro** (textos e UI).
- **Input Manager** (sistema antigo, compatível com teclado e comando Xbox).

---

## Créditos

- **Design, Arte e Programação:** hudson Alexandre Araújo Peres
- **Motor:** Unity Technologies
- **Inspiração:** Literatura de Cordel, Xilogravura Nordestina e clássicos de plataforma 2D .

---

