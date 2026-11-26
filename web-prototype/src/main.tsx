import React, { useEffect, useRef, useState } from 'react';
import { createRoot } from 'react-dom/client';
import {
  ArcRotateCamera,
  Color3,
  Engine,
  HemisphericLight,
  Mesh,
  MeshBuilder,
  PointerEventTypes,
  Scene,
  StandardMaterial,
  Vector3,
} from '@babylonjs/core';
import './styles.css';

type Tile = { id: number; kind: number; mesh: Mesh };

const COLORS = ['#ffbe55', '#ff7f8f', '#67d4c0', '#7aa7ff', '#bd8cff', '#f5e56b'];
const TILE_COUNT = 18;
const INITIAL_LIMIT = 7;

function makeScene(
  canvas: HTMLCanvasElement,
  onPick: (id: number) => void,
  onReady: (tiles: Tile[]) => void,
) {
  const engine = new Engine(canvas, true, { preserveDrawingBuffer: true, stencil: true });
  const scene = new Scene(engine);
  scene.clearColor = Color3.FromHexString('#fff8ef').toColor4(1);

  const camera = new ArcRotateCamera(
    'camera',
    -Math.PI / 2,
    1.08,
    12,
    new Vector3(0, 0, 0),
    scene,
  );
  camera.attachControl(canvas, true);
  new HemisphericLight('light', new Vector3(-1, 2, -1), scene).intensity = 1.25;

  const floor = MeshBuilder.CreateGround('floor', { width: 9, height: 6 }, scene);
  const floorMaterial = new StandardMaterial('floorMat', scene);
  floorMaterial.diffuseColor = Color3.FromHexString('#f1dfc3');
  floor.material = floorMaterial;

  const tiles: Tile[] = [];
  const kinds = Array.from({ length: TILE_COUNT }, (_, index) => Math.floor(index / 3));
  for (let index = kinds.length - 1; index > 0; index -= 1) {
    const swapIndex = Math.floor(Math.random() * (index + 1));
    [kinds[index], kinds[swapIndex]] = [kinds[swapIndex], kinds[index]];
  }

  kinds.forEach((kind, index) => {
    const x = (index % 6) * 1.25 - 3.125;
    const z = Math.floor(index / 6) * 1.45 - 1.1;
    const mesh = MeshBuilder.CreateBox(
      `tile-${index}`,
      { width: 1.04, depth: 1.04, height: 0.42 },
      scene,
    );
    mesh.position = new Vector3(x, 0.42 + (index % 3) * 0.18, z);
    const material = new StandardMaterial(`mat-${index}`, scene);
    material.diffuseColor = Color3.FromHexString(COLORS[kind]);
    material.specularColor = Color3.Black();
    material.emissiveColor = Color3.Black();
    mesh.material = material;
    mesh.metadata = { tileId: index };
    tiles.push({ id: index, kind, mesh });
  });

  scene.onPointerObservable.add((info) => {
    if (info.type !== PointerEventTypes.POINTERPICK) return;
    const id = info.pickInfo?.pickedMesh?.metadata?.tileId;
    if (info.pickInfo?.hit && id !== undefined) onPick(id);
  });

  engine.runRenderLoop(() => scene.render());
  const resize = () => engine.resize();
  window.addEventListener('resize', resize);
  onReady(tiles);

  return () => {
    window.removeEventListener('resize', resize);
    engine.stopRenderLoop();
    scene.dispose();
    engine.dispose();
  };
}

export function App() {
  const canvas = useRef<HTMLCanvasElement>(null);
  const tiles = useRef<Tile[]>([]);
  const selectedRef = useRef<number[]>([]);
  const removedRef = useRef<number[]>([]);
  const tutorialTargets = useRef<number[]>([]);
  const tutorialStartedRef = useRef(false);
  const tutorialStepRef = useRef(0);
  const tutorialCompletedRef = useRef(false);
  const winRef = useRef(false);
  const cleanup = useRef<(() => void) | null>(null);

  const [selected, setSelected] = useState<number[]>([]);
  const [removed, setRemoved] = useState<number[]>([]);
  const [coins, setCoins] = useState(0);
  const [streak, setStreak] = useState(4);
  const [combo, setCombo] = useState(0);
  const [limit, setLimit] = useState(INITIAL_LIMIT);
  const [message, setMessage] = useState('Find 3 matching toys');
  const [wave, setWave] = useState(false);
  const [win, setWin] = useState(false);
  const [tutorialStarted, setTutorialStarted] = useState(false);
  const [tutorialStep, setTutorialStep] = useState(0);
  const [tutorialCompleted, setTutorialCompleted] = useState(false);

  const refreshTileVisuals = () => {
    tiles.current.forEach((tile) => {
      const material = tile.mesh.material as StandardMaterial | null;
      if (!material) return;
      const isSelected = selectedRef.current.includes(tile.id);
      const isTutorialTarget =
        tutorialStartedRef.current && tutorialStepRef.current < tutorialTargets.current.length &&
        tutorialTargets.current[tutorialStepRef.current] === tile.id;
      material.emissiveColor = isTutorialTarget
        ? Color3.FromHexString('#fff1a8')
        : isSelected
          ? Color3.FromHexString('#fffaf0')
          : Color3.Black();
      tile.mesh.scaling.setAll(isTutorialTarget ? 1.08 : isSelected ? 1.04 : 1);
      tile.mesh.renderOutline = isTutorialTarget || isSelected;
      tile.mesh.outlineColor = isTutorialTarget
        ? Color3.FromHexString('#d88745')
        : Color3.FromHexString('#382d28');
      tile.mesh.outlineWidth = isTutorialTarget ? 0.08 : 0.06;
    });
  };

  useEffect(() => {
    refreshTileVisuals();
  }, [tutorialStarted, tutorialStep, selected, removed]);

  useEffect(() => {
    if (!canvas.current) return;
    cleanup.current = makeScene(canvas.current, handlePick, (readyTiles) => {
      tiles.current = readyTiles;
      tutorialTargets.current = readyTiles.filter((tile) => tile.kind === readyTiles[0].kind).map((tile) => tile.id);
      refreshTileVisuals();
    });
    return () => cleanup.current?.();
  }, []);

  function handlePick(id: number) {
    if (removedRef.current.includes(id) || selectedRef.current.includes(id) || winRef.current) return;

    if (!tutorialStartedRef.current) {
      setMessage('Tap START to learn the first move');
      return;
    }

    const currentTutorialStep = tutorialStepRef.current;
    const tutorialTarget = tutorialTargets.current[currentTutorialStep];
    const isExpectedTutorialPick =
      currentTutorialStep >= tutorialTargets.current.length || id === tutorialTarget;

    const tile = tiles.current.find((item) => item.id === id);
    if (!tile) return;

    const next = [...selectedRef.current, id];
    selectedRef.current = next;
    setSelected(next);

    const nextTutorialStep = currentTutorialStep + 1;
    if (isExpectedTutorialPick && currentTutorialStep < tutorialTargets.current.length) {
      tutorialStepRef.current = nextTutorialStep;
      setTutorialStep(nextTutorialStep);
      if (nextTutorialStep < tutorialTargets.current.length) {
        setMessage(`${nextTutorialStep}/3 — now tap the next glowing match`);
      } else {
        tutorialCompletedRef.current = true;
        setTutorialCompleted(true);
      }
    } else if (!isExpectedTutorialPick) {
      setMessage(`${next.length}/3 selected — choose the same color`);
    }

    const grouped = new Map<number, number[]>();
    next.forEach((tileId) => {
      const kind = tiles.current.find((item) => item.id === tileId)?.kind;
      if (kind === undefined) return;
      grouped.set(kind, [...(grouped.get(kind) ?? []), tileId]);
    });
    const matchedIds = Array.from(grouped.values()).find((group) => group.length >= 3)?.slice(0, 3) ?? [];

    if (matchedIds.length === 3) {
      matchedIds.forEach((tileId) => tiles.current.find((item) => item.id === tileId)?.mesh.setEnabled(false));
      const remaining = next.filter((tileId) => !matchedIds.includes(tileId));
      const nextRemoved = [...removedRef.current, ...matchedIds];
      removedRef.current = nextRemoved;
      selectedRef.current = remaining;
      setRemoved(nextRemoved);
      setSelected(remaining);
      setCoins((current) => current + 10);
      setCombo((current) => current + 1);
      setWave(true);
      setMessage('POP! Shockwave cascade');
      window.setTimeout(() => setWave(false), 550);
      if (nextRemoved.length >= TILE_COUNT) {
        winRef.current = true;
        setWin(true);
        setStreak((current) => current + 1);
      }
    } else if (next.length >= 3) {
      setMessage('Near miss — keep choosing until you find a matching trio');
    } else if (currentTutorialStep >= tutorialTargets.current.length) {
      setMessage(`${next.length}/3 in the toy bar`);
    }
  }

  function startTutorial() {
    tutorialStartedRef.current = true;
    tutorialStepRef.current = 0;
    setTutorialStarted(true);
    setMessage('1/3 — tap the glowing toy');
  }

  function reset() {
    selectedRef.current = [];
    removedRef.current = [];
    tutorialStartedRef.current = tutorialCompletedRef.current;
    tutorialStepRef.current = 0;
    winRef.current = false;
    setSelected([]);
    setRemoved([]);
    setCombo(0);
    setWin(false);
    setTutorialStarted(tutorialCompletedRef.current);
    setTutorialStep(0);
    setMessage('Find 3 matching toys');
    tiles.current.forEach((tile) => {
      tile.mesh.setEnabled(true);
      tile.mesh.scaling.setAll(1);
    });
  }

  function shuffle() {
    tiles.current
      .sort(() => Math.random() - 0.5)
      .forEach((tile, index) => {
        tile.mesh.position.x = (index % 6) * 1.25 - 3.125;
        tile.mesh.position.z = Math.floor(index / 6) * 1.45 - 1.1;
      });
    setMessage('Pile shuffled — rewarded stub');
  }

  return (
    <main className="app">
      <header>
        <div>
          <span className="eyebrow">TOY PILE / WEB-FIRST</span>
          <h1>Clear the pile.</h1>
          <p className="objective">Tap 3 toys of the same color to clear them.</p>
        </div>
        <div className="stats">
          <span>LEVEL 01</span>
          <b>◈ {coins}</b>
          <span>🔥 {streak}</span>
        </div>
      </header>

      <section className="game-card">
        <div className="hint">
          <span>{message}</span>
          <span className="combo">COMBO ×{combo}</span>
        </div>
        <canvas ref={canvas} className="game-canvas" aria-label="Toy pile game board" />
        <div className="bar">
          <div className="bar-label"><span>TOY BAR</span><span>{selected.length}/{limit}</span></div>
          <div className="slots">
            {Array.from({ length: limit }, (_, index) => (
              <i
                key={index}
                className={index < selected.length ? 'filled' : ''}
                style={index < selected.length ? { background: COLORS[tiles.current.find((tile) => tile.id === selected[index])?.kind ?? 0] } : undefined}
              />
            ))}
          </div>
        </div>
        <div className="actions">
          <button onClick={shuffle}>↻ Shuffle<small>REWARDED</small></button>
          <button onClick={() => { setLimit(8); setMessage('One extra slot unlocked'); }}>＋1 Slot<small>REWARDED</small></button>
        </div>
      </section>

      {!tutorialStarted && !tutorialCompleted && !win && (
        <div className="tutorial" role="dialog" aria-modal="true" aria-labelledby="tutorial-title">
          <div className="tutorial-panel">
            <span className="eyebrow">FIRST LEVEL</span>
            <h2 id="tutorial-title">Find the matching trio.</h2>
            <p>Tap three toys with the same color. They pop out, the pile shakes, and the level clears.</p>
            <ol>
              <li><b>1</b> Tap the glowing toy</li>
              <li><b>2</b> Find two more like it</li>
              <li><b>3</b> Clear the pile</li>
            </ol>
            <button onClick={startTutorial}>START LEVEL</button>
          </div>
        </div>
      )}

      {wave && <div className="shockwave" />}
      {win && (
        <div className="win">
          <div className="win-panel">
            <span className="eyebrow">CASCADE COMPLETE</span>
            <h2>Nice pile.</h2>
            <p>+10 coins · streak protected</p>
            <button onClick={reset}>NEXT LEVEL</button>
            <button className="secondary" onClick={() => setCoins((current) => current + 10)}>2× REWARD<small>REWARDED STUB</small></button>
          </div>
        </div>
      )}

      <footer><span>Web prototype · M5-Web</span><button onClick={reset}>RESET RUN</button></footer>
    </main>
  );
}

createRoot(document.getElementById('root')!).render(<React.StrictMode><App /></React.StrictMode>);
