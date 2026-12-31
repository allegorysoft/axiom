import { HugeiconsIcon } from '@hugeicons/react';
import {
  ArrowLeftRight,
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
  onMoveAssigments: (set: FeatureSetDto) => void,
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
    createDataTableActionsColumn<FeatureSetDto>(
      [
        {
          icon: <HugeiconsIcon icon={PencilEdit02Icon} aria-hidden="true" />,
          label: 'AxiomBase:Edit',
          onClick: onEdit,
        },
        {
          icon: <HugeiconsIcon icon={Package01Icon} aria-hidden="true" />,
          label: 'Axiom.Feature:Features',
          onClick: onManageFeatures,
        },
        {
          icon: <HugeiconsIcon icon={ArrowLeftRight} aria-hidden="true" />,
          label: 'Axiom.Feature:MoveAssignments',
          onClick: onMoveAssigments,
        },
        {
          icon: <HugeiconsIcon icon={Delete02Icon} aria-hidden="true" />,
          label: 'AxiomBase:Delete',
          variant: 'destructive',
          separatorBefore: true,
          onClick: onDelete,
        },
      ],
      [],
      { menuClassName: 'min-w-42' },
    ),
  ]);
}
