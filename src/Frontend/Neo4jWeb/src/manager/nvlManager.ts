import type { NeoNode, NeoRelationship } from '@/models'
import NVL from '@neo4j-nvl/base'
import type { Node, Relationship, HitTargets, NvlOptions } from '@neo4j-nvl/base'
import { ref, onUnmounted, shallowRef } from 'vue'
import { NotInitializedError } from './NotInitializedError'
import {
  ClickInteraction,
  DragNodeInteraction,
  HoverInteraction,
  PanInteraction,
  ZoomInteraction,
} from '@neo4j-nvl/interaction-handlers'

export const nvlManager = () => {
  const nvl = shallowRef<NVL | null>(null)
  const selectedElement = ref<NeoNode | NeoRelationship | undefined>(undefined)

  //#region intitialize

  // initialize
  const initialize = (container: HTMLElement) => {
    // get node data
    // TODO: replace temp data
    const nodes: NeoNode[] = [
      {
        id: '1',
        caption: 'Node 1',
        labels: ['Actor', 'Person'],
        properties: {
          name: 'Keanu Reeves',
        },
      },
      {
        id: '2',
        caption: 'Node 2',
        labels: ['Actor', 'Person'],
        properties: {
          name: 'Harrison Ford',
        },
      },
    ]

    //    const relationships: Relationship[] = [{ id: '1-2', from: '1', to: '2', caption: 'RELATES_TO' }];
    const relationships: NeoRelationship[] = [
      {
        id: '1-2',
        from: '1',
        to: '2',
        caption: 'RELATES_TO',
        type: 'Relates_To',
        properties: {
          updated: 'Today',
        },
      },
    ]
    const options: NvlOptions = {
      initialZoom: 1,
      disableWebWorkers: true, // need or wont render all
      disableTelemetry: true, // prevents cors error
    }

    nvl.value = new NVL(container, nodes, relationships, options)

    // initialize interaction-handlers
    addClickInteraction()
    addDragNodeInteraction()
    addHoverInteraction()
    addPanInteraction()
    addZoomInteraction()
  }

  const addClickInteraction = (): void => {
    if (!nvl.value) throw new NotInitializedError('nvl has not been initialized')

    const ci = new ClickInteraction(nvl.value, { selectOnClick: true })

    ci.updateCallback('onCanvasClick', () => {
      selectedElement.value = undefined
    })

    // Node Click
    ci.updateCallback('onNodeClick', (n: Node, hitElem: HitTargets) => {
      console.log('onNodeClick clicked', n, hitElem)
      const sNode: Node = nvl.value?.getSelectedNodes()?.[0] as unknown as NeoNode
      selectedElement.value = sNode as NeoNode
    })
    ci.updateCallback('onNodeDoubleClick', (n: Node, hitElem: HitTargets) => {
      console.log('Node Double Click', n, hitElem)
    })
    ci.updateCallback('onNodeRightClick', (n: Node, hitElem: HitTargets) => {
      console.log('Node Right Click', n, hitElem)
    })

    // Relationship Click
    ci.updateCallback('onRelationshipClick', (r: Relationship) => {
      console.log('Relationship Click', r)
      const sRel = nvl.value?.getSelectedRelationships()?.[0] as unknown as NeoRelationship
      selectedElement.value = sRel
    })
    ci.updateCallback('onRelationshipDoubleClick', (r: Relationship) => {
      console.log('Relationship Double Click', r)
    })
    ci.updateCallback('onRelationshipRightClick', (r: Relationship) => {
      console.log('Relationship Double Click', r)
    })
  }

  const addDragNodeInteraction = (): void => {
    if (!nvl.value) throw new NotInitializedError('nvl has not been initialized')

    new DragNodeInteraction(nvl.value)
  }

  const addHoverInteraction = (): void => {
    if (!nvl.value) throw new NotInitializedError('nvl has not been initialized')

    new HoverInteraction(nvl.value)
  }

  const addPanInteraction = (): void => {
    if (!nvl.value) throw new NotInitializedError('nvl has not been initialized')

    new PanInteraction(nvl.value)
  }

  const addZoomInteraction = (): void => {
    if (!nvl.value) throw new NotInitializedError('nvl has not been initialized')

    new ZoomInteraction(nvl.value)
  }

  //#endregion

  // Refresh
  const update = () => {
    if (!nvl.value) throw new NotInitializedError('nvl has not been initialized')
  }

  // Clean up
  onUnmounted(() => {
    if (nvl.value) {
      nvl.value.destroy()
    }
  })

  return {
    initialize,
    update,
    selectedElement,
  }
}
