<script setup lang="ts">
import { Toolbar, Button } from 'primevue'
import type { Mode } from '../Neo5jMain.type'
import { ref } from 'vue'

// incoming props
interface Neo4jToolbarProps {
  mode: Mode
}

const { mode } = defineProps<Neo4jToolbarProps>()

let disableBtn = ref<boolean>(false)

if (mode != 'Inactive') disableBtn = ref<boolean>(true)

// outgoing emits
interface Neo4jToolbarEmits {
  addNode: []
  addRelationship: []
}

const emit = defineEmits<Neo4jToolbarEmits>()

// events
const addNode = () => {
  console.log('Add Node Clicked')
  emit('addNode')
}

const addRelationship = () => {
  console.log('Add Relationship clicked')
  emit('addRelationship')
}
</script>
<template>
  <Toolbar>
    <template #start>
      <div class="mainToolbar">
        <Button
          label="Add Node"
          variant="outlined"
          :disabled="disableBtn"
          @click="addNode"
        ></Button>
        <Button
          label="Add Relationship"
          variant="outlined"
          :disabled="disableBtn"
          @click="addRelationship"
        ></Button>
      </div>
    </template>
  </Toolbar>
</template>
<style lang="css" scoped>
.mainToolbar {
  display: flex;
  gap: 0.5rem;
}
</style>
