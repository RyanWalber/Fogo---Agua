# Camp Fire with VFX Graph

Projeto Unity **6000.5.5f1**, com Universal Render Pipeline (URP) e Visual Effect Graph **17.5.0**.

## Abrir

1. Abra a pasta `Fogo` pelo Unity Hub.
2. Abra `Assets/Scenes/SampleScene.unity`.
3. Aguarde o Unity Package Manager concluir a instalação/resolução dos pacotes.
4. Pressione Play.

## Cena

A cena foi mantida simples: somente o chão escuro, a chama do `New VFX.vfx` e uma luz quente para iluminar a região do fogo. O script `CampfireSceneSetup` não cria lenha, pedras, fumaça, brasas ou camadas extras de partículas.

O flipbook usado pela chama é `Flame03_16x4.exr`, uma textura 16×4 com canal alfa, já presente em `Assets/Flipbooks`. A saída do VFX Graph continua usando o modo Additive.

## Organização

- `Assets/Flipbooks`: texturas flipbook fornecidas.
- `Assets/Scenes`: cena de demonstração.
- `Assets/Scripts`: configuração mínima da cena.
- `Assets/Settings`: assets de renderização URP.

