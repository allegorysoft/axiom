import { useEffect, useState } from 'react';
import { HugeiconsIcon } from '@hugeicons/react';
import { PlusIcon } from '@hugeicons/core-free-icons';

import { createKiotaAdapter, useTranslation } from '@axiomframework/react-core';
import {
  AxiomDataTable,
  axiomDataTableFeatures,
  Button,
} from '@axiomframework/react-theme/components';
import {
  type FeatureSetDto,
  createApiClient,
} from '@axiomframework/react-feature-management/proxy';

import { createFeatureSetColumns } from './feature-set-columns';
import { FeatureSetDialog } from './feature-set-dialog';

export function Component() {
  const t = useTranslation();
  const [sets, setSets] = useState<FeatureSetDto[]>([]);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [editingSet, setEditingSet] = useState<FeatureSetDto | null>(null);

  function loadSets() {
    fetchFeatureSets()
      .then((response) => setSets(response ?? []))
      .catch(() => {});
  }

  function openCreateDialog() {
    setEditingSet(null);
    setDialogOpen(true);
  }

  function openEditDialog(set: FeatureSetDto) {
    setEditingSet(set);
    setDialogOpen(true);
  }

  useEffect(() => {
    loadSets();
  }, []);

  const columns = createFeatureSetColumns(openEditDialog);

  return (
    <>
      <div className="mb-3 flex justify-end"></div>

      <AxiomDataTable<FeatureSetDto>
        pageTitle="Sets"
        features={axiomDataTableFeatures}
        columns={columns}
        data={sets}
        columnResizing={true}
        paginationOptions={{ showNavigationButtons: true }}
        toolbar={
          <Button variant="outline" onClick={openCreateDialog}>
            <HugeiconsIcon icon={PlusIcon} />
            {t('AxiomBase:Create')}
          </Button>
        }
      />

      <FeatureSetDialog
        open={dialogOpen}
        featureSet={editingSet}
        onOpenChange={setDialogOpen}
        onSaved={loadSets}
      />
    </>
  );
}

function fetchFeatureSets() {
  const client = createApiClient(createKiotaAdapter('Feature'));
  return client.api.featureManagement.sets.get();
}
