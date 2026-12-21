/// <reference types='vitest' />
import * as path from 'path';
import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';
import dts from 'unplugin-dts/vite';
import { viteStaticCopy } from 'vite-plugin-static-copy';

const declarationOptions = {
  tsconfigPath: path.join(import.meta.dirname, 'tsconfig.lib.json'),
  pathsToAliases: false,
  compilerOptions: {
    // Each pass includes only one entry of the composite project.
    composite: false,
    paths: {
      '@axiomframework/react-*': [
        path.resolve(import.meta.dirname, '../../dist/libs/*'),
      ],
    },
  },
};

export default defineConfig(() => ({
  root: import.meta.dirname,
  resolve: { tsconfigPaths: true },
  cacheDir: '../../node_modules/.vite/libs/account',
  plugins: [
    react(),
    viteStaticCopy({
      targets: [{ src: ['*.md', 'package.json', 'assets'], dest: '.' }],
    }),
    dts({
      ...declarationOptions,
      entryRoot: 'src',
      include: 'src/**/*.{js,jsx,ts,tsx}',
    }),
    dts({
      ...declarationOptions,
      entryRoot: 'config',
      include: 'config/**/*.{ts,tsx}',
      outDirs: '../../dist/libs/account/config',
    }),
  ],
  build: {
    target: 'esnext',
    outDir: '../../dist/libs/account',
    emptyOutDir: true,
    lib: {
      entry: {
        index: 'src/index',
        'config/index': 'config/index',
      },
      name: 'account',
      formats: ['es' as const],
    },
    rolldownOptions: {
      external: [
        /^react$/,
        /^react-dom(\/.*)?$/,
        /^react\/jsx-runtime$/,
        /^@base-ui/,
        /^@hookform/,
        /^@axiomframework/,
        'react-router',
        '@hugeicons/react',
        '@hugeicons/core-free-icons',
        'react-hook-form',
        'zod',
      ],
      output: {
        preserveModules: true,
        preserveModulesRoot: path.join(import.meta.dirname, 'src'),
      },
    },
  },
}));
