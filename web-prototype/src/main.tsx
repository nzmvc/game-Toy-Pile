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

// Procedural sound synthesizer using Web Audio API (zero external assets)
class SoundFX {
  private ctx: AudioContext | null = null;

  private getContext(): AudioContext | null {
    if (typeof window === 'undefined') return null;
    if (!this.ctx) {
      const AudioCtx =
        window.AudioContext ||
        (window as unknown as { webkitAudioContext: typeof AudioContext }).webkitAudioContext;
      if (AudioCtx) this.ctx = new AudioCtx();
    }
    if (this.ctx && this.ctx.state === 'suspended') {
      this.ctx.resume().catch(() => {});
    }
    return this.ctx;
  }

  playTap() {
    const ctx = this.getContext();
    if (!ctx) return;
    try {
      const osc = ctx.createOscillator();
      const gain = ctx.createGain();
      osc.type = 'sine';
      osc.frequency.setValueAtTime(880, ctx.currentTime);
      osc.frequency.exponentialRampToValueAtTime(440, ctx.currentTime + 0.05);
      gain.gain.setValueAtTime(0.15, ctx.currentTime);
      gain.gain.exponentialRampToValueAtTime(0.001, ctx.currentTime + 0.05);
      osc.connect(gain);
      gain.connect(ctx.destination);
      osc.start();
      osc.stop(ctx.currentTime + 0.05);
    } catch {}
  }

  playPop(combo: number) {
    const ctx = this.getContext();
    if (!ctx) return;
    try {
      const osc = ctx.createOscillator();
      const gain = ctx.createGain();
      const pitchMultiplier = Math.min(1.0 + combo * 0.08, 1.5);
      const baseFreq = 420 * pitchMultiplier;
      osc.type = 'triangle';
      osc.frequency.setValueAtTime(baseFreq, ctx.currentTime);
      osc.frequency.exponentialRampToValueAtTime(baseFreq * 1.8, ctx.currentTime + 0.09);
      gain.gain.setValueAtTime(0.22, ctx.currentTime);
      gain.gain.exponentialRampToValueAtTime(0.001, ctx.currentTime + 0.12);
      osc.connect(gain);
      gain.connect(ctx.destination);
      osc.start();
      osc.stop(ctx.currentTime + 0.12);
    } catch {}
  }

  playNearMiss() {
    const ctx = this.getContext();
    if (!ctx) return;
    try {
      const osc = ctx.createOscillator();
      const gain = ctx.createGain();
      osc.type = 'sawtooth';
      osc.frequency.setValueAtTime(260, ctx.currentTime);
      osc.frequency.linearRampToValueAtTime(220, ctx.currentTime + 0.18);
      gain.gain.setValueAtTime(0.12, ctx.currentTime);
      gain.gain.exponentialRampToValueAtTime(0.001, ctx.currentTime + 0.2);
      osc.connect(gain);
      gain.connect(ctx.destination);
      osc.start();
      osc.stop(ctx.currentTime + 0.2);
    } catch {}
  }

  playWin() {
    const ctx = this.getContext();
    if (!ctx) return;
    try {
      const notes = [523.25, 659.25, 783.99, 1046.5]; // C5, E5, G5, C6
      notes.forEach((freq, idx) => {
        const osc = ctx.createOscillator();
        const gain = ctx.createGain();
        osc.type = 'sine';
        osc.frequency.setValueAtTime(freq, ctx.currentTime + idx * 0.09);
        gain.gain.setValueAtTime(0.18, ctx.currentTime + idx * 0.09);
        gain.gain.exponentialRampToValueAtTime(0.001, ctx.currentTime + idx * 0.09 + 0.22);
        osc.connect(gain);
        gain.connect(ctx.destination);
        osc.start(ctx.currentTime + idx * 0.09);
        osc.stop(ctx.currentTime + idx * 0.09 + 0.25);
      });
    } catch {}
  }

  playFail() {
    const ctx = this.getContext();
    if (!ctx) return;
    try {
      const notes = [330, 277, 220]; // descending
      notes.forEach((freq, idx) => {
        const osc = ctx.createOscillator();
        const gain = ctx.createGain();
        osc.type = 'sine';
        osc.frequency.setValueAtTime(freq, ctx.currentTime + idx * 0.1);
        gain.gain.setValueAtTime(0.15, ctx.currentTime + idx * 0.1);
        gain.gain.exponentialRampToValueAtTime(0.001, ctx.currentTime + idx * 0.1 + 0.16);
        osc.connect(gain);
        gain.connect(ctx.destination);
        osc.start(ctx.currentTime + idx * 0.1);
        osc.stop(ctx.currentTime + idx * 0.1 + 0.18);
      });
    } catch {}
  }

  playBlocked() {
    const ctx = this.getContext();
    if (!ctx) return;
    try {
      const osc = ctx.createOscillator();
      const gain = ctx.createGain();
      osc.type = 'sawtooth';
      osc.frequency.setValueAtTime(140, ctx.currentTime);
      osc.frequency.exponentialRampToValueAtTime(70, ctx.currentTime + 0.08);
      gain.gain.setValueAtTime(0.12, ctx.currentTime);
      gain.gain.exponentialRampToValueAtTime(0.001, ctx.currentTime + 0.08);
      osc.connect(gain);
      gain.connect(ctx.destination);
      osc.start();
      osc.stop(ctx.currentTime + 0.09);
    } catch {}
  }

  playWakeUp() {
    const ctx = this.getContext();
    if (!ctx) return;
    try {
      const osc = ctx.createOscillator();
      const gain = ctx.createGain();
      osc.type = 'sine';
      osc.frequency.setValueAtTime(660, ctx.currentTime);
      osc.frequency.exponentialRampToValueAtTime(880, ctx.currentTime + 0.06);
      gain.gain.setValueAtTime(0.08, ctx.currentTime);
      gain.gain.exponentialRampToValueAtTime(0.001, ctx.currentTime + 0.08);
      osc.connect(gain);
      gain.connect(ctx.destination);
      osc.start();
      osc.stop(ctx.currentTime + 0.08);
    } catch {}
  }
}

const sfx = new SoundFX();

// Distinct vibrant colors with high contrast against the floor
const COLORS = [
  '#e76f51', // coral orange
  '#2a9d8f', // teal green
  '#f4a261', // warm gold amber
  '#457b9d', // rich steel blue
  '#9b5de5', // purple
  '#f15bb5', // magenta pink
];

export type Tile = {
  id: number;
  kind: number;
  mesh: Mesh;
  baseScale: number;
  layer: number;
  posX: number;
  posY: number;
  posZ: number;
  isBlocked: boolean;
};

export interface LevelConfig {
  level: number;
  totalTiles: number;
  kindCount: number;
  designGoal: string;
}

export function getLevelConfig(level: number): LevelConfig {
  if (level === 1) return { level: 1, totalTiles: 18, kindCount: 4, designGoal: 'Tutorial & 2-layer pile' };
  if (level === 2) return { level: 2, totalTiles: 24, kindCount: 4, designGoal: '3-layer pyramid & unlock practice' };
  if (level === 3) return { level: 3, totalTiles: 24, kindCount: 5, designGoal: 'First 5-color trap pairs' };
  if (level === 4) return { level: 4, totalTiles: 30, kindCount: 5, designGoal: '4-layer deep pile' };
  if (level === 5) return { level: 5, totalTiles: 18, kindCount: 4, designGoal: 'Breath level · Relaxed pile' };
  if (level === 6) return { level: 6, totalTiles: 30, kindCount: 5, designGoal: 'Dense multi-layer challenge' };
  if (level === 7) return { level: 7, totalTiles: 36, kindCount: 6, designGoal: '6 colors & deep occlusion' };
  if (level === 8) return { level: 8, totalTiles: 36, kindCount: 6, designGoal: 'Master pyramid cluster' };
  if (level === 9) return { level: 9, totalTiles: 24, kindCount: 4, designGoal: 'Breath level · High combo' };
  // level 10+
  const isBreath = level % 5 === 0;
  if (isBreath) {
    return { level, totalTiles: 24, kindCount: 5, designGoal: 'Breath level' };
  }
  const extraCycles = Math.floor((level - 10) / 3);
  const total = Math.min(48, 36 + extraCycles * 6);
  return { level, totalTiles: total, kindCount: 6, designGoal: 'Master pile' };
}

interface SlotDef {
  layer: number;
  x: number;
  z: number;
}

// Procedural 3D layered pile layout generator (creates staggered pyramid tiers)
function createSlots(totalTiles: number): SlotDef[] {
  const slots: SlotDef[] = [];
  const spacing = 1.30;
  if (totalTiles <= 18) {
    // 18: Layer 0 = 4x3 (12), Layer 1 = 3x2 (6)
    for (let r = 0; r < 3; r++) {
      for (let c = 0; c < 4; c++) {
        slots.push({ layer: 0, x: (c - 1.5) * spacing, z: (r - 1.0) * spacing });
      }
    }
    for (let r = 0; r < 2; r++) {
      for (let c = 0; c < 3; c++) {
        slots.push({ layer: 1, x: (c - 1.0) * spacing, z: (r - 0.5) * spacing });
      }
    }
  } else if (totalTiles <= 24) {
    // 24: Layer 0 = 5x3 (15), Layer 1 = 4x2 (8), Layer 2 = 1x1 (1)
    for (let r = 0; r < 3; r++) {
      for (let c = 0; c < 5; c++) {
        slots.push({ layer: 0, x: (c - 2.0) * spacing, z: (r - 1.0) * spacing });
      }
    }
    for (let r = 0; r < 2; r++) {
      for (let c = 0; c < 4; c++) {
        slots.push({ layer: 1, x: (c - 1.5) * spacing, z: (r - 0.5) * spacing });
      }
    }
    slots.push({ layer: 2, x: 0, z: 0 });
  } else if (totalTiles <= 30) {
    // 30: Layer 0 = 5x3 (15), Layer 1 = 4x2 (8), Layer 2 = 3x2 (6), Layer 3 = 1x1 (1)
    for (let r = 0; r < 3; r++) {
      for (let c = 0; c < 5; c++) {
        slots.push({ layer: 0, x: (c - 2.0) * spacing, z: (r - 1.0) * spacing });
      }
    }
    for (let r = 0; r < 2; r++) {
      for (let c = 0; c < 4; c++) {
        slots.push({ layer: 1, x: (c - 1.5) * spacing, z: (r - 0.5) * spacing });
      }
    }
    for (let r = 0; r < 2; r++) {
      for (let c = 0; c < 3; c++) {
        slots.push({ layer: 2, x: (c - 1.0) * spacing, z: (r - 0.5) * spacing });
      }
    }
    slots.push({ layer: 3, x: 0, z: 0 });
  } else {
    // 36: Layer 0 = 5x4 (20), Layer 1 = 4x3 (12), Layer 2 = 3x1 (3), Layer 3 = 1x1 (1)
    for (let r = 0; r < 4; r++) {
      for (let c = 0; c < 5; c++) {
        slots.push({ layer: 0, x: (c - 2.0) * spacing, z: (r - 1.5) * spacing });
      }
    }
    for (let r = 0; r < 3; r++) {
      for (let c = 0; c < 4; c++) {
        slots.push({ layer: 1, x: (c - 1.5) * spacing, z: (r - 1.0) * spacing });
      }
    }
    for (let c = 0; c < 3; c++) {
      slots.push({ layer: 2, x: (c - 1.0) * spacing, z: 0 });
    }
    slots.push({ layer: 3, x: 0, z: 0 });
  }
  return slots;
}

// Checks if a tile is covered by any higher active tile
function isTileBlocked(
  tileId: number,
  tiles: Tile[],
  removed: number[],
  selected: number[],
  popping: number[],
): boolean {
  const currentTile = tiles.find((t) => t.id === tileId);
  if (!currentTile) return false;
  return tiles.some((b) => {
    if (b.id === tileId) return false;
    if (b.layer <= currentTile.layer) return false;
    if (removed.includes(b.id) || selected.includes(b.id) || popping.includes(b.id)) return false;
    return Math.abs(b.posX - currentTile.posX) < 0.98 && Math.abs(b.posZ - currentTile.posZ) < 0.98;
  });
}

// PRNG for deterministic level generation
function createRng(seed: number) {
  let s = Math.abs(seed) % 2147483647;
  if (s <= 0) s += 2147483646;
  return () => {
    s = (s * 16807) % 2147483647;
    return (s - 1) / 2147483646;
  };
}

// Stably groups tiles in the bar so identical kinds are always placed adjacent to each other (GDD GetInsertIndex rule)
function groupBarTiles(list: number[], tiles: Tile[]): number[] {
  const kindOrder: number[] = [];
  const kindMap = new Map<number, number[]>();
  for (const id of list) {
    const tile = tiles.find((t) => t.id === id);
    if (!tile) continue;
    if (!kindMap.has(tile.kind)) {
      kindOrder.push(tile.kind);
      kindMap.set(tile.kind, []);
    }
    kindMap.get(tile.kind)!.push(id);
  }
  const result: number[] = [];
  for (const k of kindOrder) {
    result.push(...(kindMap.get(k) ?? []));
  }
  return result;
}

const TUTORIAL_STORAGE_KEY = 'toy_pile_ftue_completed_session';

function getInitialTutorialCompleted(): boolean {
  if (typeof window !== 'undefined') {
    return sessionStorage.getItem(TUTORIAL_STORAGE_KEY) === 'true';
  }
  return false;
}

export function App() {
  const canvasRef = useRef<HTMLCanvasElement>(null);
  const sceneRef = useRef<Scene | null>(null);
  const cameraRef = useRef<ArcRotateCamera | null>(null);
  const engineRef = useRef<Engine | null>(null);

  const tilesRef = useRef<Tile[]>([]);
  const selectedRef = useRef<number[]>([]);
  const removedRef = useRef<number[]>([]);
  const poppingRef = useRef<number[]>([]);
  const limitRef = useRef<number>(7);
  const hasUsedBonusSlotRef = useRef<boolean>(false);
  const isAnimatingRef = useRef<boolean>(false);

  const tutorialTargets = useRef<number[]>([]);
  const tutorialStartedRef = useRef<boolean>(getInitialTutorialCompleted());
  const tutorialStepRef = useRef<number>(0);
  const tutorialCompletedRef = useRef<boolean>(getInitialTutorialCompleted());

  const winRef = useRef<boolean>(false);
  const failRef = useRef<boolean>(false);
  const comboRef = useRef<number>(0);
  const lastMatchTimeRef = useRef<number>(0);
  const nearMissCooldownRef = useRef<number>(0);

  // React State for HUD & Modals
  const [level, setLevel] = useState<number>(1);
  const [selected, setSelected] = useState<number[]>([]);
  const [removedCount, setRemovedCount] = useState<number>(0);
  const [limit, setLimit] = useState<number>(7);
  const [hasUsedBonusSlot, setHasUsedBonusSlot] = useState<boolean>(false);
  const [coins, setCoins] = useState<number>(0);
  const [streak, setStreak] = useState<number>(1);
  const [combo, setCombo] = useState<number>(0);
  const [message, setMessage] = useState<string>('Find 3 matching toys');
  const [isNearMissShaking, setIsNearMissShaking] = useState<boolean>(false);
  const [wave, setWave] = useState<boolean>(false);
  const [win, setWin] = useState<boolean>(false);
  const [fail, setFail] = useState<boolean>(false);
  const [matchingTrio, setMatchingTrio] = useState<number[]>([]);

  const [tutorialStarted, setTutorialStarted] = useState<boolean>(tutorialCompletedRef.current);
  const [tutorialStep, setTutorialStep] = useState<number>(0);
  const [tutorialCompleted, setTutorialCompleted] = useState<boolean>(tutorialCompletedRef.current);

  const levelConfig = getLevelConfig(level);

  // Update mesh visuals on 3D board
  const refreshTileVisuals = () => {
    const isTutorialActive =
      level === 1 &&
      !tutorialCompletedRef.current &&
      tutorialStartedRef.current &&
      tutorialStepRef.current < tutorialTargets.current.length;
    const currentTutorialTargetId = isTutorialActive
      ? tutorialTargets.current[tutorialStepRef.current]
      : -1;

    tilesRef.current.forEach((tile) => {
      if (removedRef.current.includes(tile.id) || poppingRef.current.includes(tile.id)) return;

      const material = tile.mesh.material as StandardMaterial | null;
      if (!material) return;

      const isSelected = selectedRef.current.includes(tile.id);
      const isTutorialTarget = tile.id === currentTutorialTargetId;
      const blocked = isTileBlocked(
        tile.id,
        tilesRef.current,
        removedRef.current,
        selectedRef.current,
        poppingRef.current,
      );

      const wasBlocked = tile.isBlocked;
      tile.isBlocked = blocked;

      // When a tile was blocked and now becomes free, play a joyful wake-up bounce!
      if (wasBlocked && !blocked && !isSelected && !isTutorialTarget) {
        tile.mesh.scaling.setAll(1.16);
        setTimeout(() => {
          if (!removedRef.current.includes(tile.id)) {
            tile.mesh.scaling.setAll(1.0);
          }
        }, 150);
        sfx.playWakeUp();
      }

      if (isTutorialTarget) {
        // Vibrant gold outline, NO white emissive wash! (Preserves 100% natural coral/toy color)
        material.diffuseColor = Color3.FromHexString(COLORS[tile.kind]);
        material.emissiveColor = Color3.Black();
        tile.mesh.visibility = 1.0;
        tile.mesh.renderOutline = true;
        tile.mesh.outlineColor = Color3.FromHexString('#ff9800');
        tile.mesh.outlineWidth = 0.08;
      } else if (isSelected) {
        // Real selected object: preserves its natural color, dark outline, slightly lifted
        material.diffuseColor = Color3.FromHexString(COLORS[tile.kind]);
        material.emissiveColor = Color3.Black();
        tile.mesh.visibility = 1.0;
        tile.mesh.scaling.setAll(1.05);
        tile.mesh.renderOutline = true;
        tile.mesh.outlineColor = Color3.FromHexString('#201815');
        tile.mesh.outlineWidth = 0.06;
      } else if (blocked) {
        // Blocked/covered tile: Keep 100% color identity recognizable! Gentle translucency (0.72)
        // + soft diffuse (0.85) so player easily sees its true color while understanding it is locked underneath
        material.diffuseColor = Color3.FromHexString(COLORS[tile.kind]).scale(0.85);
        material.emissiveColor = Color3.Black();
        tile.mesh.visibility = 0.72;
        tile.mesh.scaling.setAll(0.96);
        tile.mesh.renderOutline = false;
      } else {
        // Normal unblocked free toy on top
        material.diffuseColor = Color3.FromHexString(COLORS[tile.kind]);
        material.emissiveColor = Color3.Black();
        tile.mesh.visibility = 1.0;
        tile.mesh.scaling.setAll(1.0);
        tile.mesh.renderOutline = false;
      }
    });
  };

  // Re-run visuals when selection, tutorial, or state changes
  useEffect(() => {
    refreshTileVisuals();
  }, [selected, tutorialStarted, tutorialStep, tutorialCompleted, level]);

  // Build a multi-layered 3D pile layout
  const buildLevel = (lvlConfig: LevelConfig, scene: Scene): Tile[] => {
    // Dispose previous tiles
    tilesRef.current.forEach((t) => {
      try {
        t.mesh.dispose();
      } catch {}
    });
    tilesRef.current = [];

    const rng = createRng(lvlConfig.level * 1000 + 77);
    const totalTiles = lvlConfig.totalTiles;
    const kindCount = lvlConfig.kindCount;

    // Distribute kinds ensuring each kind has a multiple of 3
    const triosCount = totalTiles / 3;
    const kindsDistribution: number[] = [];
    for (let i = 0; i < triosCount; i++) {
      const kind = i % kindCount;
      kindsDistribution.push(kind, kind, kind);
    }

    // Shuffle distribution deterministically
    for (let i = kindsDistribution.length - 1; i > 0; i--) {
      const j = Math.floor(rng() * (i + 1));
      [kindsDistribution[i], kindsDistribution[j]] = [kindsDistribution[j], kindsDistribution[i]];
    }

    const slotDefs = createSlots(totalTiles);

    // For level 1 tutorial, guarantee first 3 tutorial targets are in unblocked top layer slots
    if (lvlConfig.level === 1) {
      // Find 3 top layer slots (slots 12, 13, 14 have layer 1)
      const indicesWithKind0: number[] = [];
      kindsDistribution.forEach((k, idx) => {
        if (k === 0) indicesWithKind0.push(idx);
      });
      [kindsDistribution[12], kindsDistribution[indicesWithKind0[0]]] = [kindsDistribution[indicesWithKind0[0]], kindsDistribution[12]];
      [kindsDistribution[13], kindsDistribution[indicesWithKind0[1]]] = [kindsDistribution[indicesWithKind0[1]], kindsDistribution[13]];
      [kindsDistribution[14], kindsDistribution[indicesWithKind0[2]]] = [kindsDistribution[indicesWithKind0[2]], kindsDistribution[14]];
    }

    const newTiles: Tile[] = [];

    kindsDistribution.forEach((kind, index) => {
      const slot = slotDefs[index] ?? { layer: 0, x: 0, z: 0 };
      const jitterX = (rng() - 0.5) * 0.04;
      const jitterZ = (rng() - 0.5) * 0.04;
      const posX = slot.x + jitterX;
      const posZ = slot.z + jitterZ;
      const layerStep = 0.44;
      const posY = 0.22 + slot.layer * layerStep;

      // Unique 3D geometry shape based on kind with uniform ~0.38 vertical thickness and baked vertices
      let mesh: Mesh;
      const meshName = `tile_${lvlConfig.level}_${index}`;
      switch (kind % 6) {
        case 0:
          mesh = MeshBuilder.CreateBox(meshName, { width: 0.98, depth: 0.98, height: 0.38 }, scene);
          break;
        case 1:
          mesh = MeshBuilder.CreateCylinder(meshName, { diameter: 0.98, height: 0.38, tessellation: 28 }, scene);
          break;
        case 2:
          mesh = MeshBuilder.CreateSphere(meshName, { diameter: 0.95, segments: 16 }, scene);
          mesh.scaling.y = 0.40;
          mesh.bakeCurrentTransformIntoVertices();
          break;
        case 3:
          // Torus lies flat naturally in X-Z plane (thickness = 0.34); no vertical slicing
          mesh = MeshBuilder.CreateTorus(meshName, { diameter: 0.92, thickness: 0.34, tessellation: 24 }, scene);
          break;
        case 4:
          // Flat horizontal capsule
          mesh = MeshBuilder.CreateCapsule(meshName, { radius: 0.19, capSubdivisions: 6, height: 0.86 }, scene);
          mesh.rotation.z = Math.PI / 2;
          mesh.bakeCurrentTransformIntoVertices();
          break;
        case 5:
        default:
          mesh = MeshBuilder.CreateIcoSphere(meshName, { radius: 0.48, subdivisions: 2 }, scene);
          mesh.scaling.y = 0.40;
          mesh.bakeCurrentTransformIntoVertices();
          break;
      }

      mesh.position = new Vector3(posX, posY, posZ);
      // Slight tilt for playful physical feel (without causing edge penetration)
      mesh.rotation.y = (rng() - 0.5) * 0.25;

      const material = new StandardMaterial(`mat_${lvlConfig.level}_${index}`, scene);
      material.diffuseColor = Color3.FromHexString(COLORS[kind]);
      material.specularColor = Color3.FromHexString('#222222');
      material.emissiveColor = Color3.Black();
      mesh.material = material;
      mesh.metadata = { tileId: index };

      newTiles.push({
        id: index,
        kind,
        mesh,
        baseScale: 1.0,
        layer: slot.layer,
        posX,
        posY,
        posZ,
        isBlocked: false,
      });
    });

    tilesRef.current = newTiles;

    // Identify tutorial targets for level 1 (slots 12, 13, 14 on top layer)
    if (lvlConfig.level === 1) {
      tutorialTargets.current = [12, 13, 14];
    } else {
      tutorialTargets.current = [];
    }

    return newTiles;
  };

  // Initialize Babylon Engine & Scene once
  useEffect(() => {
    if (!canvasRef.current) return;

    const engine = new Engine(canvasRef.current, true, { preserveDrawingBuffer: true, stencil: true });
    engineRef.current = engine;

    const scene = new Scene(engine);
    sceneRef.current = scene;
    scene.clearColor = Color3.FromHexString('#fff8ef').toColor4(1);

    const camera = new ArcRotateCamera('camera', -Math.PI / 2, 1.05, 12.5, new Vector3(0, 0.2, 0), scene);
    cameraRef.current = camera;
    camera.attachControl(canvasRef.current, true);
    // Limit camera angles for comfortable portrait top-down casual view
    camera.lowerBetaLimit = 0.5;
    camera.upperBetaLimit = 1.35;
    camera.lowerRadiusLimit = 8;
    camera.upperRadiusLimit = 16;

    const light = new HemisphericLight('light', new Vector3(0, 3, -1), scene);
    light.intensity = 1.15;
    light.groundColor = Color3.FromHexString('#f1dfc3');

    const floor = MeshBuilder.CreateGround('floor', { width: 12, height: 10 }, scene);
    const floorMaterial = new StandardMaterial('floorMat', scene);
    floorMaterial.diffuseColor = Color3.FromHexString('#f1dfc3');
    floorMaterial.specularColor = Color3.Black();
    floor.material = floorMaterial;

    // Build Level 1 initially
    buildLevel(getLevelConfig(1), scene);
    refreshTileVisuals();

    // Setup pointer picker using genuine POINTERPICK
    scene.onPointerObservable.add((info) => {
      if (info.type !== PointerEventTypes.POINTERPICK) return;
      const id = info.pickInfo?.pickedMesh?.metadata?.tileId;
      if (info.pickInfo?.hit && id !== undefined) {
        handlePick(id);
      }
    });

    engine.runRenderLoop(() => {
      scene.render();
      // Gentle playful bobbing for the tutorial target so it stands out naturally without turning white
      if (
        level === 1 &&
        !tutorialCompletedRef.current &&
        tutorialStartedRef.current &&
        tutorialStepRef.current < tutorialTargets.current.length
      ) {
        const targetId = tutorialTargets.current[tutorialStepRef.current];
        const targetTile = tilesRef.current.find((t) => t.id === targetId);
        if (targetTile && !removedRef.current.includes(targetId) && !selectedRef.current.includes(targetId)) {
          const t = Date.now() * 0.005;
          targetTile.mesh.position.y = targetTile.posY + Math.sin(t) * 0.09;
          targetTile.mesh.scaling.setAll(1.08 + Math.sin(t) * 0.04);
        }
      }
    });

    const handleResize = () => engine.resize();
    window.addEventListener('resize', handleResize);

    return () => {
      window.removeEventListener('resize', handleResize);
      engine.stopRenderLoop();
      scene.dispose();
      engine.dispose();
    };
  }, []);

  // Camera micro-shake on match/shockwave
  const triggerCameraShake = () => {
    if (!cameraRef.current) return;
    const cam = cameraRef.current;
    const origTarget = cam.target.clone();
    let frame = 0;
    const interval = setInterval(() => {
      frame++;
      if (frame > 6) {
        cam.target = origTarget;
        clearInterval(interval);
        return;
      }
      const intensity = (6 - frame) * 0.04;
      cam.target = new Vector3(
        origTarget.x + (Math.random() - 0.5) * intensity,
        origTarget.y + (Math.random() - 0.5) * intensity,
        origTarget.z + (Math.random() - 0.5) * intensity,
      );
    }, 25);
  };

  // Physical shockwave impulse: shakes camera and gives physical micro-hop to all remaining toys in the pile
  const triggerShockwaveCascade = () => {
    triggerCameraShake();
    tilesRef.current.forEach((t) => {
      if (
        removedRef.current.includes(t.id) ||
        selectedRef.current.includes(t.id) ||
        poppingRef.current.includes(t.id)
      )
        return;
      const origY = t.posY;
      const hop = 0.12 + Math.random() * 0.06;
      t.mesh.position.y = origY + hop;
      t.mesh.rotation.y += (Math.random() - 0.5) * 0.14;
      setTimeout(() => {
        if (!removedRef.current.includes(t.id)) {
          t.mesh.position.y = origY;
        }
      }, 200);
    });
  };

  // Main interaction handler
  function handlePick(id: number) {
    if (winRef.current || failRef.current || isAnimatingRef.current) return;
    if (removedRef.current.includes(id) || selectedRef.current.includes(id)) return;

    // Check if tutorial modal is still waiting for user to click START
    if (!tutorialStartedRef.current && !tutorialCompletedRef.current) {
      setMessage('Tap START to learn the first move');
      return;
    }

    const tile = tilesRef.current.find((item) => item.id === id);
    if (!tile) return;

    // Reject picking if tile is covered/blocked by another toy on a higher layer
    if (tile.isBlocked) {
      sfx.playBlocked();
      const origX = tile.posX;
      let frame = 0;
      const wobble = setInterval(() => {
        frame++;
        if (frame > 4) {
          tile.mesh.position.x = origX;
          clearInterval(wobble);
          return;
        }
        tile.mesh.position.x = origX + (frame % 2 === 0 ? 0.06 : -0.06);
      }, 25);
      setMessage('Locked! Remove the top toys first.');
      return;
    }

    // If bar is already full, cannot pick more
    if (selectedRef.current.length >= limitRef.current) {
      handleFailTrigger();
      return;
    }

    // Play tap sound and visual squash punch
    sfx.playTap();
    tile.mesh.scaling.setAll(1.22);
    setTimeout(() => {
      if (!removedRef.current.includes(id)) {
        tile.mesh.scaling.setAll(1.05);
      }
    }, 120);

    // Tutorial step guidance
    if (!tutorialCompletedRef.current) {
      const currentTarget = tutorialTargets.current[tutorialStepRef.current];
      if (id === currentTarget) {
        const nextStep = tutorialStepRef.current + 1;
        tutorialStepRef.current = nextStep;
        setTutorialStep(nextStep);
        if (nextStep < tutorialTargets.current.length) {
          setMessage(`${nextStep}/3 — now tap the next glowing match`);
        } else {
          tutorialCompletedRef.current = true;
          setTutorialCompleted(true);
          try {
            sessionStorage.setItem(TUTORIAL_STORAGE_KEY, 'true');
          } catch {}
        }
      } else {
        setMessage('Try tapping the glowing match first');
      }
    }

    // Add to bar selection: stably group matching kinds so they sit adjacent to each other (GDD rule)
    const nextSelected = groupBarTiles([...selectedRef.current, id], tilesRef.current);
    selectedRef.current = nextSelected;
    setSelected(nextSelected);

    // Check if 3 matching tiles exist anywhere in the bar
    const grouped = new Map<number, number[]>();
    nextSelected.forEach((tileId) => {
      const t = tilesRef.current.find((item) => item.id === tileId);
      if (t === undefined) return;
      const list = grouped.get(t.kind) ?? [];
      list.push(tileId);
      grouped.set(t.kind, list);
    });

    const matchGroup = Array.from(grouped.values()).find((group) => group.length >= 3);

    if (matchGroup && matchGroup.length >= 3) {
      const matchedIds = matchGroup.slice(0, 3);
      isAnimatingRef.current = true;
      setMatchingTrio(matchedIds);

      // Brief delay (260ms) so player clearly sees the 3 tiles sitting together in the bar before popping
      setTimeout(() => {
        poppingRef.current = [...matchedIds];

        // Combo management
        const now = Date.now();
        const isCombo = now - lastMatchTimeRef.current < 2600;
        const nextCombo = isCombo ? comboRef.current + 1 : 1;
        comboRef.current = nextCombo;
        lastMatchTimeRef.current = now;
        setCombo(nextCombo);

        // Play POP sound with combo pitch
        sfx.playPop(nextCombo);

        // Smooth match-3 shrink animation on 3D meshes
        matchedIds.forEach((tileId) => {
          const matchedTile = tilesRef.current.find((item) => item.id === tileId);
          if (matchedTile) {
            let scale = 1.05;
            const shrinkInterval = setInterval(() => {
              scale -= 0.22;
              if (scale <= 0.1) {
                clearInterval(shrinkInterval);
                matchedTile.mesh.setEnabled(false);
              } else {
                matchedTile.mesh.scaling.setAll(scale);
              }
            }, 25);
          }
        });

        // Shockwave visual & physical camera/pile cascade
        setWave(true);
        triggerShockwaveCascade();
        setMessage(nextCombo > 1 ? `POP! Combo ×${nextCombo} Shockwave!` : 'POP! Shockwave cascade');
        setTimeout(() => setWave(false), 550);

        // Update state
        const remainingSelected = nextSelected.filter((tileId) => !matchedIds.includes(tileId));
        const nextRemoved = [...removedRef.current, ...matchedIds];
        removedRef.current = nextRemoved;
        selectedRef.current = remainingSelected;

        setTimeout(() => {
          isAnimatingRef.current = false;
          poppingRef.current = [];
          setMatchingTrio([]);
          setRemovedCount(nextRemoved.length);
          setSelected(remainingSelected);
          setCoins((c) => c + 10 * nextCombo);

          // Win check
          if (nextRemoved.length >= levelConfig.totalTiles) {
            winRef.current = true;
            setWin(true);
            setStreak((s) => s + 1);
            sfx.playWin();
            setMessage('Pile cleared! Victory!');
          } else if (remainingSelected.length === limitRef.current - 1) {
            checkNearMiss();
          }
        }, 200);
      }, 260);
    } else {
      // No match formed. Check Near-Miss or Fail conditions
      if (nextSelected.length >= limitRef.current) {
        setTimeout(() => {
          handleFailTrigger();
        }, 200);
      } else if (nextSelected.length === limitRef.current - 1) {
        checkNearMiss();
      } else {
        setMessage(`${nextSelected.length}/${limitRef.current} in Toy Bar`);
      }
    }
  }

  function checkNearMiss() {
    const now = Date.now();
    if (now - nearMissCooldownRef.current > 650) {
      nearMissCooldownRef.current = now;
      setIsNearMissShaking(true);
      sfx.playNearMiss();
      setMessage('Near miss! 1 slot left — find a match!');
      setTimeout(() => setIsNearMissShaking(false), 500);
    }
  }

  function handleFailTrigger() {
    failRef.current = true;
    setFail(true);
    sfx.playFail();
    setMessage('Bar full! No matching trio.');
  }

  function handleStartTutorial() {
    tutorialStartedRef.current = true;
    tutorialStepRef.current = 0;
    setTutorialStarted(true);
    setMessage('1/3 — tap the glowing toy');
    refreshTileVisuals();
  }

  function handleRetry() {
    resetLevelState(level);
  }

  function handleNextLevel() {
    const nextLevel = level + 1;
    setLevel(nextLevel);
    resetLevelState(nextLevel);
  }

  function resetLevelState(targetLevel: number) {
    selectedRef.current = [];
    removedRef.current = [];
    limitRef.current = 7;
    hasUsedBonusSlotRef.current = false;
    isAnimatingRef.current = false;
    winRef.current = false;
    failRef.current = false;
    comboRef.current = 0;
    lastMatchTimeRef.current = 0;

    setSelected([]);
    setRemovedCount(0);
    setLimit(7);
    setHasUsedBonusSlot(false);
    setCombo(0);
    setWin(false);
    setFail(false);
    setMatchingTrio([]);
    setIsNearMissShaking(false);
    setMessage('Find 3 matching toys');

    // FTUE is strictly for Level 1 only; for Level > 1 it is ALWAYS completed
    const isLevel1 = targetLevel === 1;
    const ftueDone = isLevel1 ? tutorialCompletedRef.current : true;
    tutorialStartedRef.current = ftueDone;
    tutorialStepRef.current = 0;
    setTutorialStarted(ftueDone);
    setTutorialStep(0);
    if (!isLevel1) {
      tutorialCompletedRef.current = true;
      setTutorialCompleted(true);
    }

    if (sceneRef.current) {
      const config = getLevelConfig(targetLevel);
      buildLevel(config, sceneRef.current);
      refreshTileVisuals();
    }
  }

  function handleBonusSlot() {
    if (hasUsedBonusSlotRef.current) return;
    hasUsedBonusSlotRef.current = true;
    limitRef.current = 8;
    setLimit(8);
    setHasUsedBonusSlot(true);
    if (failRef.current) {
      // Resume from fail
      failRef.current = false;
      setFail(false);
      setMessage('Extra slot added! 1 space opened.');
    } else {
      setMessage('Toy Bar expanded to 8 slots!');
    }
  }

  function handleShuffle() {
    if (winRef.current || failRef.current || isAnimatingRef.current) return;
    const available = tilesRef.current.filter(
      (t) => !removedRef.current.includes(t.id) && !selectedRef.current.includes(t.id),
    );
    if (available.length <= 1) return;

    // Shuffle their positions in place with a slight spring
    const positions = available.map((t) => t.mesh.position.clone());
    for (let i = positions.length - 1; i > 0; i--) {
      const j = Math.floor(Math.random() * (i + 1));
      [positions[i], positions[j]] = [positions[j], positions[i]];
    }

    available.forEach((t, i) => {
      t.mesh.position = positions[i];
      t.posX = positions[i].x;
      t.posY = positions[i].y;
      t.posZ = positions[i].z;
      t.mesh.scaling.setAll(1.15);
      setTimeout(() => {
        if (!removedRef.current.includes(t.id)) {
          t.mesh.scaling.setAll(1.0);
        }
      }, 150);
    });

    sfx.playTap();
    refreshTileVisuals();
    setMessage('Pile shuffled — new matches revealed!');
  }

  // Debug/QA shortcut to instantly simulate filling 7 slots with non-matching tiles
  function handleTestFail() {
    if (winRef.current || failRef.current || isAnimatingRef.current) return;
    const available = tilesRef.current.filter(
      (t) => !removedRef.current.includes(t.id) && !selectedRef.current.includes(t.id),
    );
    const byKind = new Map<number, number[]>();
    available.forEach((t) => {
      const list = byKind.get(t.kind) ?? [];
      list.push(t.id);
      byKind.set(t.kind, list);
    });

    const testSelection: number[] = [];
    const kinds = Array.from(byKind.keys());
    for (const k of kinds) {
      const ids = byKind.get(k) ?? [];
      const takeCount = Math.min(2, ids.length, limitRef.current - testSelection.length);
      testSelection.push(...ids.slice(0, takeCount));
      if (testSelection.length >= limitRef.current) break;
    }

    if (testSelection.length === limitRef.current) {
      selectedRef.current = testSelection;
      setSelected(testSelection);
      handleFailTrigger();
      setMessage('7/7 Bar Full test triggered — Try +1 Slot now!');
    }
  }

  const isNearMissState = selected.length === limit - 1;

  return (
    <main className="app">
      <header>
        <div>
          <span className="eyebrow">TOY PILE · TILE MATCH</span>
          <h1>Clear the pile.</h1>
          <p className="objective">Tap 3 toys of the same color to pop them.</p>
        </div>
        <div className="stats">
          <span>LEVEL {level < 10 ? `0${level}` : level}</span>
          <b>◈ {coins}</b>
          <span>🔥 {streak}</span>
        </div>
      </header>

      <section className="game-card">
        <div className="hint">
          <span className={isNearMissState ? 'near-miss-text' : ''}>{message}</span>
          <span className={`combo ${combo > 1 ? 'combo-active' : ''}`}>
            {combo > 1 ? `COMBO ×${combo}` : 'COMBO ×1'}
          </span>
        </div>

        <canvas ref={canvasRef} className="game-canvas" aria-label="Toy pile game board" />

        <div className={`bar ${isNearMissShaking ? 'bar-shaking' : ''} ${isNearMissState ? 'bar-near-miss' : ''}`}>
          <div className="bar-label">
            <span>
              TOY BAR · {selected.length}/{limit}
            </span>
            {isNearMissState && <span className="near-miss-badge">NEAR MISS!</span>}
            {hasUsedBonusSlot && <span className="expanded-badge">+1 SLOT ACTIVE</span>}
          </div>
          <div className="slots" style={{ '--slot-count': limit } as React.CSSProperties}>
            {Array.from({ length: limit }, (_, index) => {
              const tileId = selected[index];
              const tile = tileId !== undefined ? tilesRef.current.find((t) => t.id === tileId) : null;
              const isFilled = tile !== null && tile !== undefined;
              const isMatched = tileId !== undefined && matchingTrio.includes(tileId);
              return (
                <i
                  key={index}
                  className={`slot-item ${isFilled ? 'filled' : ''} ${isMatched ? 'matching-pulse' : ''}`}
                  style={isFilled ? { backgroundColor: COLORS[tile.kind] } : undefined}
                >
                  {isFilled && <span className="slot-shine" />}
                </i>
              );
            })}
          </div>
        </div>

        <div className="actions">
          <button onClick={handleShuffle} title="Shuffle available toys">
            ↻ Shuffle
            <small>REWARDED</small>
          </button>
          <button
            onClick={handleBonusSlot}
            disabled={hasUsedBonusSlot}
            className={hasUsedBonusSlot ? 'disabled-button' : ''}
            title={hasUsedBonusSlot ? 'Already expanded this level' : 'Add 1 slot for this level'}
          >
            {hasUsedBonusSlot ? '✓ 8 Slots Active' : '＋1 Slot'}
            <small>{hasUsedBonusSlot ? 'USED (1/LEVEL)' : 'REWARDED'}</small>
          </button>
        </div>
      </section>

      {/* Tutorial modal (Level 1 only, strictly never shown on Level > 1) */}
      {level === 1 && !tutorialStarted && !tutorialCompleted && !win && !fail && (
        <div className="modal-backdrop" role="dialog" aria-modal="true" aria-labelledby="tutorial-title">
          <div className="modal-panel tutorial-panel">
            <span className="eyebrow">HOW TO PLAY</span>
            <h2 id="tutorial-title">Find the matching trio.</h2>
            <p>Tap 3 toys of the same color. They fly to your Toy Bar, pop together, and shake the pile!</p>
            <ol>
              <li>
                <b>1</b> Tap the glowing gold toy
              </li>
              <li>
                <b>2</b> Find 2 more of the same color
              </li>
              <li>
                <b>3</b> Clear the pile without filling the bar
              </li>
            </ol>
            <button className="primary-button" onClick={handleStartTutorial}>
              START LEVEL
            </button>
          </div>
        </div>
      )}

      {/* Shockwave effect */}
      {wave && <div className="shockwave" />}

      {/* Win Modal */}
      {win && (
        <div className="modal-backdrop win-modal" role="dialog" aria-modal="true">
          <div className="modal-panel win-panel">
            <div className="confetti-holder">
              <span className="confetti-piece p1" />
              <span className="confetti-piece p2" />
              <span className="confetti-piece p3" />
              <span className="confetti-piece p4" />
            </div>
            <span className="eyebrow">CASCADE COMPLETE</span>
            <h2>Nice pile!</h2>
            <p>Level {level} cleared · +{10 * Math.max(combo, 1)} coins</p>
            <button className="primary-button" onClick={handleNextLevel}>
              NEXT LEVEL
            </button>
            <button
              className="secondary-button"
              onClick={() => {
                setCoins((c) => c + 20);
                setMessage('2× Reward claimed!');
              }}
            >
              2× REWARD<small>REWARDED STUB</small>
            </button>
          </div>
        </div>
      )}

      {/* Fail Modal */}
      {fail && (
        <div className="modal-backdrop fail-modal" role="dialog" aria-modal="true">
          <div className="modal-panel fail-panel">
            <span className="eyebrow alert-eyebrow">BAR FULL</span>
            <h2>Out of slots!</h2>
            <p>Your Toy Bar filled up before finding a matching trio.</p>
            {!hasUsedBonusSlot ? (
              <button className="primary-button highlight-button" onClick={handleBonusSlot}>
                CONTINUE WITH +1 SLOT<small>EXPAND TO 8 SLOTS</small>
              </button>
            ) : null}
            <button className="secondary-button" onClick={handleRetry}>
              RETRY LEVEL
            </button>
          </div>
        </div>
      )}

      <footer>
        <span>Toy Pile · M5-Web Prototype</span>
        <div className="footer-links">
          <button
            className="test-button"
            onClick={handleTestFail}
            title="Barı 7/7 doldurup Fail ve +1 Slot akışını test et"
          >
            ⚡ TEST FAIL (7/7)
          </button>
          <button onClick={() => resetLevelState(level)}>RESET RUN</button>
        </div>
      </footer>
    </main>
  );
}

createRoot(document.getElementById('root')!).render(
  <React.StrictMode>
    <App />
  </React.StrictMode>,
);
