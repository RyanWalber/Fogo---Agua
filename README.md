# Camp Fire with VFX Graph

Projeto Unity **6000.5.5f1**, URP, com Visual Effect Graph 17.5.0.

## Abrir
1. Abra a pasta `Fogo` pelo Unity Hub.
2. Abra `Assets/Scenes/SampleScene.unity`.
3. Aguarde o Unity importar as texturas e compilar os scripts.
4. Pressione Play.

## Cena
A cena mantém o VFX Graph original e monta uma apresentação de fogueira com lenha, pedras, chamas flipbook, fumaça, brasas e iluminação quente. O componente `CampfireSceneSetup` cria os elementos auxiliares uma única vez e usa as texturas do diretório `Assets/Flipbooks`.

## Organização
- `Assets/Flipbooks`: texturas flipbook fornecidas.
- `Assets/Scenes`: cena de demonstração.
- `Assets/Scripts`: configuração da cena e efeitos auxiliares.
- `Assets/Settings`: configurações URP originais.

## Observação
Os efeitos auxiliares são Particle Systems URP com flipbooks. O asset `New VFX.vfx` permanece no projeto como o gráfico VFX principal, para inspeção e edição no Visual Effect Graph.
