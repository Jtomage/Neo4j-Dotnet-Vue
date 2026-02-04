<script setup lang="ts">
import { isNode, type NeoNode, type NeoRelationship } from '@/models'
import { ref, watch } from 'vue'
import JsonEditor from 'vue3-ts-jsoneditor'
import { Card, Button } from 'primevue'
import type { DetailsCardEmit, DetailsCardProps } from './DetailsCard.types'
import type { Mode } from '../Neo5jMain.type'

// incoming props
const mode = defineModel<Mode>('mode', { required: true })

const { entity } = defineProps<DetailsCardProps>()

// outgoing props
const emit = defineEmits<DetailsCardEmit>()

//#region "Data"

const data = ref({})

console.log('entity', entity)

// update the json based on the entity passed in
watch(
  () => entity,
  () => {
    if (entity === undefined) {
      console.log('entity is undefined')
      data.value = {}
    } else if (isNode(entity)) {
      console.log('Details Card. Is Node')
      const tNode = entity as NeoNode
      data.value = { label: tNode.labels, properties: entity.properties }
    } else {
      console.log('Details Card. Is Relationship')
      const tRel = entity as NeoRelationship
      data.value = { from: tRel.from, to: tRel.to, type: tRel.type, properties: entity.properties }
    }
  },
)
//#endregion

//#region "Buttons"

const handleCancel = () => {
  data.value = {}
  mode.value = 'Inactive'
  emit('cancelled')
}

const handleSave = () => {
  console.log('Add Save Code here')
  refreshParent()
}

const handleDelete = () => {
  console.log('Add Delete code here')
  refreshParent()
}

//#endRegion

const refreshParent = () => {
  console.log('refresh parent')
  data.value = {}
  mode.value = 'Inactive'
  emit('dataChanged')
}
</script>
<style lang="css" module>
.splitButton {
  display: flex;
  justify-content: space-between;
}
</style>
<template>
  <Card v-if="entity !== undefined">
    <template #title>
      <span :class="$style.splitButton">
        {{ entity.id === '' ? 'New' : entity.id }}
        <Button
          icon="pi pi-trash"
          aria-label="delete"
          severity="danger"
          size="small"
          @click="handleDelete"
        />
      </span>
    </template>
    <template #content>
      <json-editor
        height="500"
        mode="tree"
        query-language-ids="jsonpath"
        query-language-id="jsonpath"
        v-model="data"
        :dark-theme="true"
        :main-menu-bar="false"
        :navigation-bar="true"
        :read-only="mode == 'Inactive' ? true : false"
      />
    </template>
    <template #footer>
      <div :class="$style.splitButton">
        <Button
          label="Cancel"
          severity="secondary"
          variant="outlined"
          class="w-full"
          @click="handleCancel"
        />
        <Button label="Save" class="w-full" @click="handleSave" />
      </div>
    </template>
  </Card>
</template>
