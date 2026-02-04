<script setup lang="ts">
import { ref, onMounted, inject } from 'vue'
import Neo4jToolbar from './toolbar/Neo4jToolbar.vue'
import DetailsCard from './DetailsCard/DetailsCard.vue'
import type { Mode } from './Neo5jMain.type'
import { nvlManager } from '@/manager'
import type { NeoNode, NeoRelationship } from '@/models'
import { NeoGraphElementsServiceKey } from '@/service'

const containerRef = ref<HTMLElement | null>(null)
const mode = ref<Mode>('Inactive')
const { initialize, selectedElement } = nvlManager()

// get graph services
const graphService = inject(NeoGraphElementsServiceKey)

// initialize data
onMounted(() => {
  if (containerRef.value) {
    console.log('Container Found')

    // check graph servies
    if (graphService) {
      //load data
      console.log('graphService Found')
    }

    initialize(containerRef.value)
  }
})

//#region Toolbar events

// tool bar
const toolbarAddNode = () => {
  console.log('toolbar Add Node')
  mode.value = 'Add'
  selectedElement.value = { id: '', labels: [], properties: {} } as NeoNode
}

const toolBarAddRelationship = () => {
  console.log('toolbar Add relationship')
  mode.value = 'Add'
  selectedElement.value = { id: '', from: '', to: '', type: '', properties: {} } as NeoRelationship
}

//#endregion

//#region "events"

const refreshData = () => {
  console.log('RefreshData')
}

//#endregion
</script>
<template>
  <div>
    <div ref="containerRef" style="height: 500px; width: 100%; border: 2px white solid"></div>
    <Neo4jToolbar
      :mode="mode"
      @add-node="toolbarAddNode"
      @add-relationship="toolBarAddRelationship"
    />
  </div>
  <div>
    <DetailsCard :mode="mode" :entity="selectedElement" @data-changed="refreshData" />
  </div>
</template>
