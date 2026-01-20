<script setup lang="ts">
import { NVL } from '@neo4j-nvl/base'
import type { NvlOptions } from '@neo4j-nvl/base'
import { ref, onMounted } from 'vue'
import { Card } from 'primevue'
import { GraphData } from './Neo4j/GraphData'
import type { NeoNode, NeoRelationship } from '@/controllers'
import Neo4jToolbar from './toolbar/Neo4jToolbar.vue'

const containerRef = ref<HTMLElement | null>(null);

onMounted(() => {
  console.log("neo4jContainer", containerRef.value)
  if (containerRef.value) {
    console.log("Container Found")
    // const nodes: Node[] = [
    //   { id: '1', caption: 'Node 1', name: "Keanu Reeves" },
    //   { id: '2', caption: 'Node 2' },
    // ];
    const nodes: NeoNode[] = [
      { 
        id: '1', 
        caption: 'Node 1', 
        labels: ["Actor", "Person"], 
        properties: {
          name: "Keanu Reeves"
        }  
      },
      { 
        id: '2', 
        caption: 'Node 2',
        labels: ["Actor", "Person"],
        properties: {
          name: "Harrison Ford"
        }
      },
    ];

//    const relationships: Relationship[] = [{ id: '1-2', from: '1', to: '2', caption: 'RELATES_TO' }];
    const relationships: NeoRelationship[] = [
      { id: '1-2',
        from: "1",
        to: "2",
        caption: "RELATES_TO",
        labels: ["Relates_To"]
      }
    ]
    const options: NvlOptions = {
      initialZoom: 1,
      disableWebWorkers: true, // need or wont render all
      disableTelemetry: true, // prevents cors error
    };

    // Initialize the NVL instance
    const nvl = new NVL(containerRef.value, nodes, relationships, options)
    const gd = new GraphData(nvl);
    gd.initialize();
  }
})
</script>
<template>
  <div>
    <div ref="containerRef" style="height: 500px; width: 100%"></div>
    <Neo4jToolbar />
  </div>
  <div style="height: 500px; width: 500px">
    <Card>
      <template #title>Card Title</template>
      <template #content>
        <p>
          Lorem ipsum dolor sit amet, consectetur adipisicing elit. Inventore sed consequuntur error
          repudiandae numquam deserunt quisquam repellat libero asperiores earum nam nobis, culpa
          ratione quam perferendis esse, cupiditate neque quas!
        </p>
      </template>
    </Card>
  </div>
</template>
