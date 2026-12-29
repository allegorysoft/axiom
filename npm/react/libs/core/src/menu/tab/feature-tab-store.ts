import { createTabStore } from './tab-store';
import { createTabHooks } from './tab-hooks';

export const featureTabStore = createTabStore();

export const {
  useTabStore: useFeatureTabStore,
  useTabGroups: useFeatureTabGroups,
  useTabGroup: useFeatureTabGroup,
  useTabItems: useFeatureTabItems,
} = createTabHooks(featureTabStore);
