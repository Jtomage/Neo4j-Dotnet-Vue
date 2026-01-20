<script setup lang="ts">
    import { NVL } from '@neo4j-nvl/base'
    import type { Node, Relationship, NvlOptions } from '@neo4j-nvl/base'
    import { ref, onMounted } from 'vue'

    const containerRef = ref<HTMLElement | null>(null);

    onMounted(() => {
    if (containerRef.value) {
        const nodes: Node[] = [{ id: '1', caption: 'Node 1' }, { id: '2', caption: 'Node 2' }];
        const relationships: Relationship[] = [{ id: '1-2', from: '1', to: '2', caption: 'RELATES_TO' }];
        const options: NvlOptions = { 
            initialZoom: 1,
             disableWebWorkers: true, // need or wont render all 
             disableTelemetry: true     // prevents cors error
            };

        // Initialize the NVL instance
        new NVL(containerRef.value, nodes, relationships, options);
        
        // You can now interact with the nvl instance, e.g., to add interaction handlers
        // You may also want to import and use interaction handlers from @neo4j-nvl/interaction-handlers
        // if you need interactivity.
    }
});
</script>
<template>
    <div ref="containerRef" style="height: 500px; width: 500px;">
    </div>
</template>