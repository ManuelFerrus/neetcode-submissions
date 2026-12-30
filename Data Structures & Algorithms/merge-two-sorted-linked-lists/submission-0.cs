/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */
 
public class Solution {
    public ListNode MergeTwoLists(ListNode list1, ListNode list2) {
        ListNode curr1 = list1;
        ListNode curr2 = list2;

        ListNode head = null;
        ListNode tail = null;

        while (curr1 != null && curr2 != null)
        {
            ListNode selected;

            // Seleccionar el nodo menor
            if (curr1.val <= curr2.val)
            {
                selected = curr1;
                curr1 = curr1.next;
            }
            else
            {
                selected = curr2;
                curr2 = curr2.next;
            }

            // Agregar el nodo seleccionado
            if (head == null)
            {
                head = selected;
                tail = selected;
            }
            else
            {
                tail.next = selected;
                tail = tail.next;
            }
        }

        // Conectar los nodos restantes
        ListNode remaining = curr1 != null ? curr1 : curr2;

        if (head == null)
        {
            head = remaining;
        }
        else
        {
            tail.next = remaining;
        }

        return head;   
    }
}