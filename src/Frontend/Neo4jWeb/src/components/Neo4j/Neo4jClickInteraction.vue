<script setup lang="ts">
    import { NVL } from '@neo4j-nvl/base'
    import type { Node, Relationship, NvlOptions } from '@neo4j-nvl/base'
    import { ClickInteraction } from '@neo4j-nvl/interaction-handlers';
    import { ref, onMounted } from 'vue';

    const containerRef = ref<HTMLElement | null>(null);

    onMounted(() => {
        if (containerRef.value) {
            const nodes: Node[] = [{ id: '1', caption: 'Node 1' }, { id: '2', caption: 'Node 2' }];
            const relationships: Relationship[] = [{ id: '1-2', from: '1', to: '2', caption: 'RELATES_TO' }];
            const options: NvlOptions = { 
                initialZoom: 1,
                disableWebWorkers: true, // need or wont render at all 
                disableTelemetry: true     // prevents cors error
                };

            // Initialize the NVL instance
            const nvl = new NVL(containerRef.value, nodes, relationships, options);

            const clickInteraction = new ClickInteraction(nvl);

            clickInteraction.updateCallback('onNodeClick', (node: Node) => {
                console.log('Node clicked', node)
            });
        }
    })
</script>
<template>
    <div ref="containerRef" style="height: 500px; width: 500px;">
    </div>
</template>