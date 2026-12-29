import { HugeiconsIcon } from '@hugeicons/react';
import {
  Delete02Icon,
  Package01Icon,
  PencilEdit02Icon,
} from '@hugeicons/core-free-icons';

import {
  createDataTableActionsColumn,
  createDataTableColumnHelper,
  DataTableSortingHeader,
} from '@axiomframework/react-theme/components';
import type { FeatureSetDto } from '@axiomframework/react-feature-management/proxy';

export function createFeatureSetColumns(
  onEdit: (set: FeatureSetDto) => void,
  onManageFeatures: (set: FeatureSetDto) => void,
  onDelete: (set: FeatureSetDto) => void,
) {
  const columnHelper = createDataTableColumnHelper<FeatureSetDto>();

  return columnHelper.columns([
    columnHelper.accessor('name', {
      id: 'name',
      header: ({ column }) => (
        <DataTableSortingHeader column={column} title="Axiom.Feature:Name" />
      ),
    }),
    createDataTableActionsColumn<FeatureSetDto>([
      {
        icon: <HugeiconsIcon icon={PencilEdit02Icon} aria-hidden="true" />,
        label: 'AxiomTheme:Edit',
        onClick: onEdit,
      },
      {
        icon: <HugeiconsIcon icon={Package01Icon} aria-hidden="true" />,
        label: 'Axiom.Feature:Features',
        onClick: onManageFeatures,
      },
      {
        icon: <HugeiconsIcon icon={Delete02Icon} aria-hidden="true" />,
        label: 'AxiomTheme:Delete',
        variant: 'destructive',
        onClick: onDelete,
      },
    ]),
  ]);
}
