<script setup lang="ts">
    import { Toolbar, Button } from 'primevue';

    const addNode = () => {
        console.log("Add Node Clicked");
    }

    const addRelationship = () => {
        console.log("Add Relationship clicked")
    }
</script>
<template>
    <Toolbar>
        <template #start>
            <div class="mainToolbar">
                <Button label="Add Node" variant="outlined" @click="addNode"></button>
                <Button label="Add Relationship" variant="outlined" @click="addRelationship"></button>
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