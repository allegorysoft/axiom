import { useEffect, useState } from 'react';
import { HugeiconsIcon } from '@hugeicons/react';
import { Delete02Icon, PencilEdit02Icon } from '@hugeicons/core-free-icons';

import { createKiotaAdapter } from '@axiomframework/react-core';
import {
  AxiomDataTable,
  axiomDataTableFeatures,
  createDataTableActionsColumn,
  createDataTableColumnHelper,
  DataTableSortingHeader,
} from '@axiomframework/react-theme/components';
import {
  type FeatureSetDto,
  createApiClient,
} from '@axiomframework/react-feature-management/proxy';

const columnHelper = createDataTableColumnHelper<FeatureSetDto>();
const columns = columnHelper.columns([
  columnHelper.accessor('name', {
    id: 'name',
    header: ({ column }) => (
      <DataTableSortingHeader column={column} title="Name" />
    ),
  }),
  createDataTableActionsColumn<FeatureSetDto>([
    {
      icon: <HugeiconsIcon icon={PencilEdit02Icon} aria-hidden="true" />,
      label: 'AxiomTheme:Edit',
      onClick: () => {},
    },
    {
      icon: <HugeiconsIcon icon={Delete02Icon} aria-hidden="true" />,
      label: 'AxiomTheme:Delete',
      variant: 'destructive',
      onClick: () => {},
    },
  ]),
]);

export function Component() {
  const [sets, setSets] = useState<FeatureSetDto[]>([]);

  useEffect(() => {
    fetchFeatureSets().then((response) => {
      setSets(response ?? []);
    });
  }, []);

  return (
    <AxiomDataTable<FeatureSetDto>
      pageTitle="Sets"
      features={axiomDataTableFeatures}
      columns={columns}
      data={sets}
      columnResizing={true}
      paginationOptions={{ showNavigationButtons: true }}
    />
  );
}

function fetchFeatureSets() {
  const client = createApiClient(createKiotaAdapter('Feature'));
  return client.api.featureManagement.sets.get();
}
